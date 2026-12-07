using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Northgate.Api.Common.Errors;
using Northgate.Api.Common.Serialization;
using Northgate.Domain.Quotes.Review;
using Quote = Northgate.Api.Modules.Quotes.Contracts.QuoteResponse;
using PolicyDetail = Northgate.Api.Modules.Policies.Contracts.PolicyResponse;
using Xunit;

namespace Northgate.Api.Tests;

public sealed class TestClock : TimeProvider
{
    public DateTimeOffset Current { get; set; } = DateTimeOffset.Parse("2026-12-07T15:00:00Z");
    public override DateTimeOffset GetUtcNow() => Current;
}
public sealed class ApiFactory(string? path = null, string threshold = "500000.00") : WebApplicationFactory<Program>
{
    public string DatabasePath { get; } = path ?? Path.Combine(Path.GetTempPath(), "northgate-tests", Guid.NewGuid().ToString(), "test.db");
    public TestClock Clock { get; } = new();
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?> { ["Database:Path"] = DatabasePath, ["Review:Threshold"] = threshold }));
        builder.ConfigureServices(services => { services.RemoveAll<TimeProvider>(); services.AddSingleton<TimeProvider>(Clock); });
    }
}
public sealed class QuoteFlowTests
{
    private static object Input(string value = "100000.00", string date = "2026-12-07", string type = "office") => new { businessName = "Synthetic Test Business", businessType = type, insuredValue = value, startDate = date };
    private static async Task<Quote> Create(HttpClient client, string value = "100000.00", string date = "2026-12-07", string type = "office")
    {
        var response = await client.PostAsJsonAsync("/api/quotes", Input(value, date, type));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<Quote>(ApiJson.Options))!;
    }
    private static async Task<ApiProblem> Error(HttpResponseMessage response, string code, HttpStatusCode status)
    {
        Assert.Equal(status, response.StatusCode); Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        var problem = (await response.Content.ReadFromJsonAsync<ApiProblem>(ApiJson.Options))!;
        Assert.Equal(code, problem.Code.ToString()); Assert.Equal((int)status, problem.Status); Assert.NotEmpty(problem.TraceId); return problem;
    }
    [Theory]
    [InlineData("office", "100000.00", "150.00")]
    [InlineData("retailShop", "100000.00", "210.00")]
    [InlineData("restaurant", "100000.00", "340.00")]
    [InlineData("workshop", "100000.00", "450.00")]
    [InlineData("office", "500000.00", "600.00")]
    [InlineData("office", "500000.01", "660.00")]
    [InlineData("workshop", "2000000.00", "9900.00")]
    [InlineData("office", "10000.00", "150.00")]
    public async Task Rating_matches_assessment_boundaries(string type, string value, string premium)
    {
        using var host = new ApiFactory(); using var client = host.CreateClient();
        var quote = await Create(client, value, type: type); Assert.Equal(premium, quote.AnnualPremium);
        Assert.Equal(decimal.Parse(value) > 500000m, quote.Review.Required);
    }
    [Theory]
    [InlineData("9999.99")][InlineData("2000000.01")][InlineData("10000.001")][InlineData("NaN")]
    public async Task Invalid_values_return_field_errors(string value)
    {
        using var host = new ApiFactory(); using var client = host.CreateClient();
        var problem = await Error(await client.PostAsJsonAsync("/api/quotes", Input(value)), "VALIDATION_FAILED", HttpStatusCode.BadRequest);
        Assert.True(problem.Errors.ContainsKey("insuredValue"));
    }
    [Fact]
    public async Task Start_date_range_is_inclusive_and_leap_anniversary_is_explicit()
    {
        using var host = new ApiFactory(); using var client = host.CreateClient();
        await Create(client, date: "2027-02-05");
        await Error(await client.PostAsJsonAsync("/api/quotes", Input(date: "2027-02-06")), "VALIDATION_FAILED", HttpStatusCode.BadRequest);
        await Error(await client.PostAsJsonAsync("/api/quotes", Input(date: "2026-12-06")), "VALIDATION_FAILED", HttpStatusCode.BadRequest);
        host.Clock.Current = DateTimeOffset.Parse("2028-02-29T15:00:00Z");
        var quote = await Create(client, date: "2028-02-29"); Assert.Equal(new DateOnly(2029, 2, 27), quote.EndDate);
    }
    [Fact]
    public async Task Review_is_enforced_and_issuance_has_one_immutable_audited_movement()
    {
        using var host = new ApiFactory(); using var client = host.CreateClient();
        var quote = await Create(client, "500000.01");
        await Error(await client.PostAsync($"/api/quotes/{quote.Id}/issue", null), "QUOTE_REVIEW_REQUIRED", HttpStatusCode.Conflict);
        var review = await client.PostAsJsonAsync($"/api/quotes/{quote.Id}/review", new { decision = "approved", reason = "Synthetic exposure checked." }); review.EnsureSuccessStatusCode();
        var responses = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => client.PostAsync($"/api/quotes/{quote.Id}/issue", null)));
        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        var conflict = await Error(Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Conflict), "QUOTE_ALREADY_ISSUED", HttpStatusCode.Conflict);
        var policy = (await responses.Single(r => r.StatusCode == HttpStatusCode.Created).Content.ReadFromJsonAsync<PolicyDetail>(ApiJson.Options))!;
        Assert.Equal(policy.Id, conflict.ExistingPolicyId); Assert.Equal(quote.AnnualPremium, policy.AnnualPremiumInForce);
        Assert.Single(policy.Versions); var movement = Assert.Single(policy.Movements); Assert.Equal("agent-demo", movement.Actor); Assert.NotEmpty(movement.Reason);
        using var connection = DatabaseProbe.Open(host.DatabasePath);
        foreach (var table in new[] { "PremiumMovements", "PolicyVersions", "ReviewDecisions" })
        {
            using var update = connection.CreateCommand(); update.CommandText = $"UPDATE {table} SET payload='changed';"; Assert.Throws<SqliteException>(() => update.ExecuteNonQuery());
            using var delete = connection.CreateCommand(); delete.CommandText = $"DELETE FROM {table};"; Assert.Throws<SqliteException>(() => delete.ExecuteNonQuery());
        }
        Assert.Equal(1L, DatabaseProbe.Scalar(connection, null, "SELECT COUNT(*) FROM Policies;"));
        Assert.Equal(1L, DatabaseProbe.Scalar(connection, null, "SELECT COUNT(*) FROM PremiumMovements;"));
        Assert.Equal(1L, DatabaseProbe.Scalar(connection, null, "PRAGMA foreign_keys;"));
    }
    [Fact]
    public async Task Rejection_repeat_review_and_exact_expiry_are_enforced()
    {
        using var host = new ApiFactory(); using var client = host.CreateClient();
        var rejected = await Create(client, "500000.01");
        (await client.PostAsJsonAsync($"/api/quotes/{rejected.Id}/review", new { decision = "rejected", reason = "Synthetic risk rejected." })).EnsureSuccessStatusCode();
        await Error(await client.PostAsync($"/api/quotes/{rejected.Id}/issue", null), "QUOTE_REJECTED", HttpStatusCode.Conflict);
        await Error(await client.PostAsJsonAsync($"/api/quotes/{rejected.Id}/review", new { decision = "approved", reason = "Another decision." }), "QUOTE_REVIEW_NOT_PENDING", HttpStatusCode.Conflict);
        var expired = await Create(client); host.Clock.Current = new DateTimeOffset(expired.ExpiresAt);
        await Error(await client.PostAsync($"/api/quotes/{expired.Id}/issue", null), "QUOTE_EXPIRED", HttpStatusCode.Conflict);
    }
    [Fact]
    public async Task Valid_quote_can_issue_after_start_and_survives_restart_with_rule_snapshot()
    {
        string path; Guid quoteId; Guid policyId;
        using (var host = new ApiFactory())
        {
            path = host.DatabasePath; using var client = host.CreateClient(); var quote = await Create(client); quoteId = quote.Id;
            host.Clock.Current = host.Clock.Current.AddDays(1);
            var response = await client.PostAsync($"/api/quotes/{quoteId}/issue", null); response.EnsureSuccessStatusCode();
            policyId = (await response.Content.ReadFromJsonAsync<PolicyDetail>(ApiJson.Options))!.Id;
        }
        using var restarted = new ApiFactory(path, "50000.00"); using var next = restarted.CreateClient();
        var stored = (await next.GetFromJsonAsync<Quote>($"/api/quotes/{quoteId}", ApiJson.Options))!; Assert.False(stored.Review.Required); Assert.Equal("500000.00", stored.Review.Threshold);
        Assert.Equal(policyId, (await next.GetFromJsonAsync<PolicyDetail>($"/api/policies/{policyId}", ApiJson.Options))!.Id);
        Assert.True((await Create(next)).Review.Required);
    }
    [Fact]
    public async Task Approved_review_survives_restart_and_can_still_issue()
    {
        string path; Guid id;
        using (var host = new ApiFactory())
        {
            path = host.DatabasePath; using var client = host.CreateClient(); var quote = await Create(client, "500000.01"); id = quote.Id;
            (await client.PostAsJsonAsync($"/api/quotes/{id}/review", new { decision = "approved", reason = "Synthetic persisted approval." })).EnsureSuccessStatusCode();
        }
        using var restarted = new ApiFactory(path, "1000000.00"); using var next = restarted.CreateClient();
        var stored = (await next.GetFromJsonAsync<Quote>($"/api/quotes/{id}", ApiJson.Options))!;
        Assert.True(stored.Review.Required); Assert.Equal(ReviewState.Approved, stored.Review.State); Assert.Equal("Synthetic persisted approval.", stored.Review.Decision!.Reason);
        Assert.Equal(HttpStatusCode.Created, (await next.PostAsync($"/api/quotes/{id}/issue", null)).StatusCode);
    }
    [Fact]
    public async Task Failed_movement_insert_rolls_back_issue_and_allows_retry()
    {
        using var host = new ApiFactory(); using var client = host.CreateClient(); var quote = await Create(client);
        using var connection = DatabaseProbe.Open(host.DatabasePath);
        DatabaseProbe.Execute(connection, null, "CREATE TRIGGER test_failure BEFORE INSERT ON PremiumMovements BEGIN SELECT RAISE(ABORT,'Synthetic test failure.'); END;");
        await Error(await client.PostAsync($"/api/quotes/{quote.Id}/issue", null), "INTERNAL_ERROR", HttpStatusCode.InternalServerError);
        Assert.Equal(0L, DatabaseProbe.Scalar(connection, null, "SELECT COUNT(*) FROM Policies;")); Assert.Equal(0L, DatabaseProbe.Scalar(connection, null, "SELECT COUNT(*) FROM PolicyVersions;"));
        DatabaseProbe.Execute(connection, null, "DROP TRIGGER test_failure;");
        var retry = await client.PostAsync($"/api/quotes/{quote.Id}/issue", null);
        Assert.Equal(HttpStatusCode.Created, retry.StatusCode);
        Assert.Equal("NC-00000001", (await retry.Content.ReadFromJsonAsync<PolicyDetail>(ApiJson.Options))!.PolicyNumber);
        Assert.Equal(1L, DatabaseProbe.Scalar(connection, null, "SELECT value FROM PolicyNumberCounters WHERE name='policy';"));
    }
    [Fact]
    public async Task Forward_migration_preserves_the_existing_policy_number_sequence()
    {
        using var host = new ApiFactory();
        Directory.CreateDirectory(Path.GetDirectoryName(host.DatabasePath)!);
        using (var connection = DatabaseProbe.Open(host.DatabasePath))
        {
            var assembly = typeof(Northgate.Infrastructure.DependencyInjection).Assembly;
            using var stream = assembly.GetManifestResourceStream(assembly.GetManifestResourceNames().Single(name => name.EndsWith("001_initial.sql", StringComparison.Ordinal)))!;
            using var reader = new StreamReader(stream);
            DatabaseProbe.Execute(connection, null, reader.ReadToEnd());
            // Minimal legacy storage fixture: this test isolates migration/numbering, not document rehydration.
            DatabaseProbe.Execute(connection, null, """
                CREATE TABLE SchemaMigrations (version INTEGER PRIMARY KEY, applied_at TEXT NOT NULL);
                INSERT INTO SchemaMigrations VALUES (1,'2026-12-07T15:00:00Z');
                INSERT INTO Quotes VALUES ('10000000-0000-4000-8000-000000000001',10000000,15000,'{}');
                INSERT INTO Policies (sequence,id,quote_id,payload)
                VALUES (42,'20000000-0000-4000-8000-000000000001','10000000-0000-4000-8000-000000000001','{}');
                """);
        }
        using var client = host.CreateClient();
        var quote = await Create(client);
        var issue = await client.PostAsync($"/api/quotes/{quote.Id}/issue", null);
        Assert.Equal(HttpStatusCode.Created, issue.StatusCode);
        Assert.Equal("NC-00000043", (await issue.Content.ReadFromJsonAsync<PolicyDetail>(ApiJson.Options))!.PolicyNumber);
        using var migrated = DatabaseProbe.Open(host.DatabasePath);
        Assert.Equal(2L, DatabaseProbe.Scalar(migrated, null, "SELECT COUNT(*) FROM SchemaMigrations;"));
        Assert.Equal("{}", DatabaseProbe.Scalar(migrated, null, "SELECT payload FROM Policies WHERE sequence=42;"));
    }
    [Theory]
    [InlineData("{")]
    [InlineData("{\"businessName\":\"Synthetic\",\"insuredValue\":\"100000.00\",\"startDate\":\"2026-12-07\"}")]
    [InlineData("{\"businessName\":\"Synthetic\",\"businessType\":\"unknown\",\"insuredValue\":\"100000.00\",\"startDate\":\"2026-12-07\"}")]
    [InlineData("{\"businessName\":\"Synthetic\",\"businessType\":\"office\",\"insuredValue\":\"100000.00\",\"startDate\":\"2026-12-07\",\"unknown\":true}")]
    public async Task Binding_failures_use_the_same_problem_envelope(string json)
    {
        using var host = new ApiFactory(); using var client = host.CreateClient();
        await Error(await client.PostAsync("/api/quotes", new StringContent(json, System.Text.Encoding.UTF8, "application/json")), "VALIDATION_FAILED", HttpStatusCode.BadRequest);
    }
}
