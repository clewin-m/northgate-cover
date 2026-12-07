using System.Net;
using System.Net.Http.Json;
using Northgate.Api.Common.Errors;
using Northgate.Api.Common.Serialization;
using Northgate.Api.Modules.Policies.Contracts;
using Northgate.Api.Modules.Quotes.Contracts;
using Xunit;

namespace Northgate.Api.Tests.Policies;

public sealed class CancellationTests
{
    private static async Task<PolicyResponse> Issue(ApiFactory host, HttpClient client, string value = "200000.00", string? start = null)
    {
        var quoteResponse = await client.PostAsJsonAsync("/api/quotes", new
        {
            businessName = "Synthetic Cancellation Office", businessType = "office", insuredValue = value,
            startDate = start ?? host.Clock.Current.ToString("yyyy-MM-dd")
        });
        Assert.Equal(HttpStatusCode.Created, quoteResponse.StatusCode);
        var quote = (await quoteResponse.Content.ReadFromJsonAsync<QuoteResponse>(ApiJson.Options))!;
        var response = await client.PostAsync($"/api/quotes/{quote.Id}/issue", null);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<PolicyResponse>(ApiJson.Options))!;
    }

    private static Task<HttpResponseMessage> Cancel(HttpClient client, Guid id, string date, int version = 1, string reason = "Synthetic business closure.") =>
        client.PostAsJsonAsync($"/api/policies/{id}/cancellations", new { effectiveDate = date, reason, expectedVersion = version });

    private static Task<PolicyResponse?> Get(HttpClient client, Guid id) =>
        client.GetFromJsonAsync<PolicyResponse>($"/api/policies/{id}", ApiJson.Options);

    private static async Task<PolicyResponse> Success(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<PolicyResponse>(ApiJson.Options))!;
    }

    private static async Task<ApiProblem> Error(HttpResponseMessage response, string code, HttpStatusCode status = HttpStatusCode.Conflict)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        var error = (await response.Content.ReadFromJsonAsync<ApiProblem>(ApiJson.Options))!;
        Assert.Equal(code, error.Code.ToString());
        Assert.NotEmpty(error.TraceId);
        return error;
    }

    [Theory]
    [InlineData("2027-01-01", "2027-01-01", "200000.00", "-240.00")]
    [InlineData("2027-01-01", "2027-07-01", "200000.00", "-120.99")]
    [InlineData("2027-01-01", "2027-12-31", "200000.00", "-0.66")]
    [InlineData("2028-01-01", "2028-07-01", "200000.00", "-120.66")]
    [InlineData("2028-01-01", "2028-12-31", "126575.00", "-0.42")]
    public async Task Refund_uses_actual_days_and_rounds_half_cents_away_from_zero(string start, string effective, string value, string refund)
    {
        using var host = new ApiFactory();
        host.Clock.Current = DateTimeOffset.Parse(start + "T15:00:00Z");
        using var client = host.CreateClient();
        var initial = await Issue(host, client, value);
        var result = await Success(await Cancel(client, initial.Id, effective));

        Assert.Equal(refund, result.Movements[1].Amount);
        Assert.Equal(2, result.Version);
        Assert.Equal(initial.Versions[0], result.Versions[0]);
        Assert.Equal(initial.Movements[0], result.Movements[0]);
        Assert.Equal("agent-demo", result.Movements[1].Actor);
        Assert.Equal(host.Clock.Current.UtcDateTime, result.Movements[1].RecordedAt);
        Assert.Equal("Synthetic business closure.", result.Movements[1].Reason);
        Assert.Equal("0.00", result.Versions[1].AnnualPremium);
        Assert.Equal(DateOnly.Parse(effective), result.ScheduledCancellationDate);
    }

    [Theory]
    [InlineData("2027-07-01", "-120.99")]
    [InlineData("2027-09-01", "-80.22")]
    public async Task Scheduled_cancellation_refunds_the_endorsed_premium_and_changes_status_only_on_its_date(string date, string refund)
    {
        using var host = new ApiFactory();
        host.Clock.Current = DateTimeOffset.Parse("2027-01-01T15:00:00Z");
        using var client = host.CreateClient();
        var initial = await Issue(host, client, "100000.00");
        var endorsed = await Success(await client.PostAsJsonAsync($"/api/policies/{initial.Id}/endorsements",
            new { insuredValue = "200000.00", effectiveDate = "2027-07-01", reason = "Synthetic additional contents.", expectedVersion = 1 }));
        var result = await Success(await Cancel(client, initial.Id, date, 2));

        Assert.Equal(refund, result.Movements[2].Amount);
        Assert.Equal("150.00", result.AnnualPremiumInForce);
        Assert.Equal("100000.00", result.InsuredValue);
        Assert.Equal(Northgate.Domain.Policies.PolicyStatus.Active, result.Status);
        Assert.Equal(endorsed.Versions[1], result.Versions[1]);
        Assert.Equal(endorsed.Movements[1], result.Movements[1]);

        host.Clock.Current = DateTimeOffset.Parse(date + "T00:00:00Z").AddTicks(-1);
        var before = (await Get(client, initial.Id))!;
        Assert.Equal(date == "2027-07-01" ? "150.00" : "240.00", before.AnnualPremiumInForce);
        Assert.Equal(Northgate.Domain.Policies.PolicyStatus.Active, before.Status);
        host.Clock.Current = host.Clock.Current.AddTicks(1);
        var effective = (await Get(client, initial.Id))!;
        Assert.Equal("0.00", effective.AnnualPremiumInForce);
        Assert.Equal("200000.00", effective.InsuredValue);
        Assert.Equal(Northgate.Domain.Policies.PolicyStatus.Cancelled, effective.Status);
        host.Clock.Current = DateTimeOffset.Parse("2028-01-01T00:00:00Z");
        Assert.Equal(Northgate.Domain.Policies.PolicyStatus.Cancelled, (await Get(client, initial.Id))!.Status);
    }

    [Fact]
    public async Task Scheduled_cancellation_closes_all_changes_and_effective_cancellation_is_not_active()
    {
        using var host = new ApiFactory(); using var client = host.CreateClient();
        var policy = await Issue(host, client);
        await Success(await Cancel(client, policy.Id, "2026-12-08"));
        await Error(await Cancel(client, policy.Id, "2026-12-09", 2), "POLICY_CHANGE_CLOSED");
        await Error(await client.PostAsJsonAsync($"/api/policies/{policy.Id}/endorsements",
            new { insuredValue = "300000.00", effectiveDate = "2026-12-08", reason = "Synthetic forbidden change.", expectedVersion = 2 }), "POLICY_CHANGE_CLOSED");
        host.Clock.Current = DateTimeOffset.Parse("2026-12-08T00:00:00Z");
        await Error(await Cancel(client, policy.Id, "2026-12-08", 2), "POLICY_NOT_ACTIVE");
        await Error(await client.PostAsJsonAsync($"/api/policies/{policy.Id}/endorsements",
            new { insuredValue = "300000.00", effectiveDate = "2026-12-08", reason = "Synthetic forbidden change.", expectedVersion = 2 }), "POLICY_NOT_ACTIVE");
        Assert.Equal(2, (await Get(client, policy.Id))!.Version);
    }

    [Fact]
    public async Task Invalid_requests_stale_versions_ordering_and_missing_policies_return_uniform_errors_without_mutation()
    {
        using var host = new ApiFactory(); using var client = host.CreateClient();
        var policy = await Issue(host, client);
        foreach (var date in new[] { "2026-12-06", "2027-12-07", "invalid-date" })
            await Error(await Cancel(client, policy.Id, date), "VALIDATION_FAILED", HttpStatusCode.BadRequest);
        var blank = await Error(await Cancel(client, policy.Id, "2026-12-07", reason: " "), "VALIDATION_FAILED", HttpStatusCode.BadRequest);
        Assert.Contains("reason", blank.Errors.Keys);
        await Error(await Cancel(client, Guid.NewGuid(), "2026-12-07"), "POLICY_NOT_FOUND", HttpStatusCode.NotFound);
        await Error(await Cancel(client, policy.Id, "2026-12-07", 2), "VERSION_CONFLICT");
        await Success(await client.PostAsJsonAsync($"/api/policies/{policy.Id}/endorsements",
            new { insuredValue = "300000.00", effectiveDate = "2027-02-01", reason = "Synthetic scheduled change.", expectedVersion = 1 }));
        await Error(await Cancel(client, policy.Id, "2027-01-01", 2), "CHANGE_ORDER_CONFLICT");
        Assert.Equal(2, (await Get(client, policy.Id))!.Version);
        host.Clock.Current = DateTimeOffset.Parse("2027-12-07T00:00:00Z");
        await Error(await Cancel(client, policy.Id, "2027-12-07", 2), "POLICY_NOT_ACTIVE");
    }

    [Fact]
    public async Task Future_start_policy_can_cancel_on_first_cover_day_but_not_before_it()
    {
        using var host = new ApiFactory(); using var client = host.CreateClient();
        var policy = await Issue(host, client, "100000.00", "2026-12-10");
        await Error(await Cancel(client, policy.Id, "2026-12-09"), "VALIDATION_FAILED", HttpStatusCode.BadRequest);
        var scheduled = await Success(await Cancel(client, policy.Id, "2026-12-10"));
        Assert.Equal("-150.00", scheduled.Movements[1].Amount);
        Assert.False(scheduled.CoverageHasStarted);
        Assert.Equal("150.00", scheduled.AnnualPremiumInForce);
    }

    [Fact]
    public async Task Concurrent_cancellations_create_only_one_version_and_refund()
    {
        using var host = new ApiFactory(); using var client = host.CreateClient();
        var policy = await Issue(host, client);
        var responses = await Task.WhenAll(Cancel(client, policy.Id, "2026-12-08"), Cancel(client, policy.Id, "2026-12-08"));
        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.OK);
        await Error(Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Conflict), "POLICY_CHANGE_CLOSED");
        var saved = (await Get(client, policy.Id))!;
        Assert.Equal(2, saved.Version); Assert.Equal(2, saved.Movements.Length);
    }

    [Fact]
    public async Task Failed_refund_insert_rolls_back_cancellation_and_success_survives_restart()
    {
        string path; Guid id;
        using (var host = new ApiFactory())
        {
            path = host.DatabasePath; using var client = host.CreateClient();
            var policy = await Issue(host, client); id = policy.Id;
            using var database = DatabaseProbe.Open(path);
            DatabaseProbe.Execute(database, null, "CREATE TRIGGER fail_cancellation BEFORE INSERT ON PremiumMovements WHEN NEW.version_sequence=2 BEGIN SELECT RAISE(ABORT,'Synthetic refund failure.'); END;");
            await Error(await Cancel(client, id, "2026-12-07"), "INTERNAL_ERROR", HttpStatusCode.InternalServerError);
            var unchanged = (await Get(client, id))!;
            Assert.Null(unchanged.ScheduledCancellationDate); Assert.Equal(1, unchanged.Version);
            Assert.Equal("240.00", unchanged.AnnualPremiumInForce);
            Assert.Equal(1L, DatabaseProbe.Scalar(database, null, "SELECT COUNT(*) FROM PolicyVersions;"));
            DatabaseProbe.Execute(database, null, "DROP TRIGGER fail_cancellation;");
            await Success(await Cancel(client, id, "2026-12-07"));
        }
        using var restarted = new ApiFactory(path); using var next = restarted.CreateClient();
        var saved = (await Get(next, id))!;
        Assert.Equal(Northgate.Domain.Policies.PolicyStatus.Cancelled, saved.Status);
        Assert.Equal("0.00", saved.AnnualPremiumInForce);
        Assert.Equal("-240.00", saved.Movements[1].Amount);
        using var db = DatabaseProbe.Open(path);
        Assert.Throws<Microsoft.Data.Sqlite.SqliteException>(() => DatabaseProbe.Execute(db, null, "UPDATE PremiumMovements SET amount_cents=1 WHERE version_sequence=2;"));
        Assert.Throws<Microsoft.Data.Sqlite.SqliteException>(() => DatabaseProbe.Execute(db, null, "DELETE FROM PolicyVersions WHERE sequence=2;"));
    }
}
