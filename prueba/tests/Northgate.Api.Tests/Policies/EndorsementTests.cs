using System.Net;
using System.Net.Http.Json;
using Northgate.Api.Common.Errors;
using Northgate.Api.Common.Serialization;
using Northgate.Api.Modules.Policies.Contracts;
using Northgate.Api.Modules.Quotes.Contracts;
using Xunit;

namespace Northgate.Api.Tests.Policies;

public sealed class EndorsementTests
{
    private static async Task<PolicyResponse> Issue(ApiFactory host, HttpClient client, string value = "100000.00")
    {
        var quote = await client.PostAsJsonAsync("/api/quotes", new { businessName = "Synthetic Endorsement Office", businessType = "office", insuredValue = value, startDate = host.Clock.Current.ToString("yyyy-MM-dd") });
        Assert.Equal(HttpStatusCode.Created, quote.StatusCode);
        var result = (await quote.Content.ReadFromJsonAsync<QuoteResponse>(ApiJson.Options))!;
        var issue = await client.PostAsync($"/api/quotes/{result.Id}/issue", null);
        return (await issue.Content.ReadFromJsonAsync<PolicyResponse>(ApiJson.Options))!;
    }
    private static Task<HttpResponseMessage> Change(HttpClient client, PolicyResponse policy, string value, string date, int version = 1, string reason = "Synthetic contents change.") =>
        client.PostAsJsonAsync($"/api/policies/{policy.Id}/endorsements", new { insuredValue = value, effectiveDate = date, reason, expectedVersion = version });
    private static async Task<PolicyResponse> Success(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<PolicyResponse>(ApiJson.Options))!;
    }
    private static async Task Error(HttpResponseMessage response, string code, HttpStatusCode status = HttpStatusCode.Conflict)
    {
        Assert.Equal(status, response.StatusCode); Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<ApiProblem>(ApiJson.Options))!.Code.ToString());
    }
    [Theory]
    [InlineData("100000.00", "200000.00", "45.37")]
    [InlineData("200000.00", "100000.00", "-45.37")]
    [InlineData("10000.00", "20000.00", "0.00")]
    public async Task Scheduled_change_prorates_signed_amount_and_preserves_current_values(string oldValue, string newValue, string amount)
    {
        using var host = new ApiFactory(); host.Clock.Current = DateTimeOffset.Parse("2027-01-01T15:00:00Z"); using var client = host.CreateClient();
        var initial = await Issue(host, client, oldValue);
        var changed = await Success(await Change(client, initial, newValue, "2027-07-01"));
        Assert.Equal(2, changed.Version); Assert.Equal(initial.InsuredValue, changed.InsuredValue);
        Assert.Equal(initial.AnnualPremiumInForce, changed.AnnualPremiumInForce);
        Assert.Equal(initial.Versions[0], changed.Versions[0]); Assert.Equal(initial.Movements[0], changed.Movements[0]);
        Assert.Equal(amount, changed.Movements[1].Amount); Assert.Equal("agent-demo", changed.Movements[1].Actor);
        Assert.Equal(newValue, changed.Versions[1].InsuredValue);
        host.Clock.Current = DateTimeOffset.Parse("2027-07-01T00:00:00Z");
        var effective = (await client.GetFromJsonAsync<PolicyResponse>($"/api/policies/{initial.Id}", ApiJson.Options))!;
        Assert.Equal(newValue, effective.InsuredValue); Assert.Equal(changed.Versions[1].AnnualPremium, effective.AnnualPremiumInForce);
    }
    [Theory]
    [InlineData("2027-01-01", "2027-01-01", "90.00")]
    [InlineData("2027-01-01", "2027-12-31", "0.25")]
    [InlineData("2028-01-01", "2028-07-01", "45.25")]
    public async Task First_last_day_and_leap_term_use_actual_calendar_days(string start, string effective, string amount)
    {
        using var host = new ApiFactory(); host.Clock.Current = DateTimeOffset.Parse(start+"T15:00:00Z"); using var client = host.CreateClient();
        var policy = await Issue(host, client);
        var changed = await Success(await Change(client, policy, "200000.00", effective));
        Assert.Equal(amount, changed.Movements[1].Amount);
    }
    [Fact]
    public async Task Positive_and_negative_half_cent_movements_round_away_from_zero()
    {
        foreach (var (oldValue,newValue,amount) in new[] { ("100000.00","126525.00","0.01"),("126525.00","100000.00","-0.01") })
        {
            using var host = new ApiFactory(); host.Clock.Current = DateTimeOffset.Parse("2028-01-01T15:00:00Z"); using var client = host.CreateClient();
            var policy = await Issue(host,client,oldValue);
            var changed = await Success(await Change(client,policy,newValue,"2028-12-31"));
            Assert.Equal(amount,changed.Movements[1].Amount);
        }
    }
    [Fact]
    public async Task Concurrent_changes_reject_stale_version_and_history_is_never_rewritten()
    {
        using var host = new ApiFactory(); using var client = host.CreateClient(); var policy = await Issue(host, client);
        var responses = await Task.WhenAll(Change(client, policy, "200000.00", "2026-12-07"), Change(client, policy, "300000.00", "2026-12-07"));
        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        await Error(Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Conflict), "VERSION_CONFLICT");
        var saved = (await client.GetFromJsonAsync<PolicyResponse>($"/api/policies/{policy.Id}", ApiJson.Options))!;
        Assert.Equal(2, saved.Version); Assert.Equal(2, saved.Movements.Length); Assert.Equal(policy.Movements[0], saved.Movements[0]);
        var next = await Success(await Change(client, policy, "100000.00", "2026-12-07", 2));
        Assert.Equal(3, next.Version); Assert.Equal("150.00", next.AnnualPremiumInForce);
    }
    [Fact]
    public async Task Ordering_dates_value_and_reason_failures_have_no_partial_effect()
    {
        using var host = new ApiFactory(); using var client = host.CreateClient(); var policy = await Issue(host, client);
        await Error(await Change(client, policy, "200000.00", "2026-12-06"), "VALIDATION_FAILED", HttpStatusCode.BadRequest);
        await Error(await Change(client, policy, "200000.00", "2027-12-07"), "VALIDATION_FAILED", HttpStatusCode.BadRequest);
        await Error(await Change(client, policy, "9999.99", "2026-12-07"), "VALIDATION_FAILED", HttpStatusCode.BadRequest);
        await Error(await Change(client, policy, "200000.00", "2026-12-07", reason: " "), "VALIDATION_FAILED", HttpStatusCode.BadRequest);
        await Success(await Change(client, policy, "200000.00", "2027-02-01"));
        await Error(await Change(client, policy, "300000.00", "2027-01-01", 2), "CHANGE_ORDER_CONFLICT");
        var stored = (await client.GetFromJsonAsync<PolicyResponse>($"/api/policies/{policy.Id}", ApiJson.Options))!; Assert.Equal(2, stored.Version);
        host.Clock.Current = DateTimeOffset.Parse("2027-12-07T00:00:00Z");
        await Error(await Change(client, policy, "300000.00", "2027-12-07", 2), "POLICY_NOT_ACTIVE");
    }
    [Fact]
    public async Task Policy_history_is_loaded_from_guarded_records_not_mutable_projection_copies()
    {
        using var host = new ApiFactory(); using var client = host.CreateClient(); var policy = await Issue(host,client);
        await Success(await Change(client,policy,"200000.00","2026-12-07"));
        using var db=DatabaseProbe.Open(host.DatabasePath);
        DatabaseProbe.Execute(db,null,"UPDATE Policies SET payload=replace(payload,'\"amount\":\"150.00\"','\"amount\":\"999.00\"');");
        var stored=(await client.GetFromJsonAsync<PolicyResponse>($"/api/policies/{policy.Id}",ApiJson.Options))!;
        Assert.Equal("150.00",stored.Movements[0].Amount); Assert.Equal("90.00",stored.Movements[1].Amount);
    }
    [Fact]
    public async Task Movement_failure_rolls_back_projection_and_version_then_change_survives_restart()
    {
        string path; Guid id;
        using (var host = new ApiFactory())
        {
            path = host.DatabasePath; using var client = host.CreateClient(); var policy = await Issue(host, client); id = policy.Id;
            using var db = DatabaseProbe.Open(path);
            DatabaseProbe.Execute(db, null, "CREATE TRIGGER fail_endorsement BEFORE INSERT ON PremiumMovements WHEN NEW.version_sequence=2 BEGIN SELECT RAISE(ABORT,'Synthetic failure.'); END;");
            await Error(await Change(client, policy, "200000.00", "2026-12-07"), "INTERNAL_ERROR", HttpStatusCode.InternalServerError);
            var stored = (await client.GetFromJsonAsync<PolicyResponse>($"/api/policies/{id}", ApiJson.Options))!; Assert.Equal(1, stored.Version);
            Assert.Equal(1L, DatabaseProbe.Scalar(db,null,"SELECT COUNT(*) FROM PolicyVersions;"));
            DatabaseProbe.Execute(db,null,"DROP TRIGGER fail_endorsement;");
            await Success(await Change(client, policy, "200000.00", "2026-12-07"));
        }
        using var restarted = new ApiFactory(path); using var next = restarted.CreateClient();
        var result = (await next.GetFromJsonAsync<PolicyResponse>($"/api/policies/{id}", ApiJson.Options))!;
        Assert.Equal(2,result.Version); Assert.Equal("240.00",result.AnnualPremiumInForce); Assert.Equal(2,result.Movements.Length);
    }
}
