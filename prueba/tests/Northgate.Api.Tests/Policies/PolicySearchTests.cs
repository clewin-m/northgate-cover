using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Northgate.Api.Common.Errors;
using Northgate.Api.Common.Serialization;
using Northgate.Api.Modules.Policies.Contracts;
using Northgate.Api.Modules.Quotes.Contracts;
using Xunit;

namespace Northgate.Api.Tests.Policies;

public sealed class PolicySearchTests
{
    private static async Task<PolicyResponse> Issue(ApiFactory host, HttpClient client, string name, string value = "100000.00", string? date = null)
    {
        var response = await client.PostAsJsonAsync("/api/quotes", new { businessName = name, businessType = "office", insuredValue = value, startDate = date ?? host.Clock.Current.ToString("yyyy-MM-dd") });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var quote = (await response.Content.ReadFromJsonAsync<QuoteResponse>(ApiJson.Options))!;
        var issued = await client.PostAsync($"/api/quotes/{quote.Id}/issue", null);
        Assert.Equal(HttpStatusCode.Created, issued.StatusCode);
        return (await issued.Content.ReadFromJsonAsync<PolicyResponse>(ApiJson.Options))!;
    }

    private static async Task<PolicyPageResponse> Search(HttpClient client, string query = "")
    {
        var response = await client.GetAsync("/api/policies" + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<PolicyPageResponse>(ApiJson.Options))!;
    }

    [Fact]
    public async Task Search_is_case_insensitive_literal_and_parameterized_with_stable_pages()
    {
        using var host = new ApiFactory(); using var client = host.CreateClient();
        var first = await Issue(host, client, "Synthetic Älpha Bakery");
        await Issue(host, client, "Synthetic beta Office");
        var third = await Issue(host, client, "Synthetic ÄLPHA Supplies");
        var literal = await Issue(host, client, "Synthetic 100%_Agency");
        var matching = await Search(client, "?search=" + Uri.EscapeDataString("  älPhA  "));
        Assert.Equal(new[] { first.Id, third.Id }, matching.Items.Select(item => item.Id));
        Assert.Equal(2, matching.TotalCount);
        var number = await Search(client, "?search=" + first.PolicyNumber.ToLowerInvariant());
        Assert.Equal(first.Id, Assert.Single(number.Items).Id);
        Assert.Equal(literal.Id, Assert.Single((await Search(client, "?search=%25_")).Items).Id);
        Assert.Empty((await Search(client, "?search=" + Uri.EscapeDataString("' OR 1=1--"))).Items);
        var all = await Search(client, "?search=%20%20");
        Assert.Equal(4, all.TotalCount); Assert.Equal(1, all.Page); Assert.Equal(20, all.PageSize);
        var page1 = await Search(client, "?pageSize=2");
        var page2 = await Search(client, "?page=2&pageSize=2");
        Assert.Equal(all.Items.Select(item => item.Id), page1.Items.Concat(page2.Items).Select(item => item.Id));
        Assert.Equal(4, page2.TotalCount);
        var beyond = await Search(client, "?page=2147483647&pageSize=100");
        Assert.Empty(beyond.Items); Assert.Equal(4, beyond.TotalCount);
        Assert.Empty((await Search(client, "?search=Synthetic&status=cancelled")).Items);
    }

    [Theory]
    [InlineData("2027-01-01T00:00:00Z", 3, 2, "240.00")]
    [InlineData("2027-01-10T00:00:00Z", 3, 2, "360.00")]
    [InlineData("2027-01-20T00:00:00Z", 2, 3, "360.00")]
    public async Task Search_status_and_financial_projection_match_detail_at_utc_boundaries(string instant, int activeCount, int cancelledCount, string premium)
    {
        using var host = new ApiFactory(); host.Clock.Current = DateTimeOffset.Parse("2026-01-01T15:00:00Z");
        using var client = host.CreateClient();
        await Issue(host, client, "Synthetic Expired Office");
        var oldCancelled = await Issue(host, client, "Synthetic Old Cancelled Office");
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync($"/api/policies/{oldCancelled.Id}/cancellations", new { effectiveDate = "2026-01-02", reason = "Synthetic closure.", expectedVersion = 1 })).StatusCode);
        host.Clock.Current = DateTimeOffset.Parse("2027-01-01T00:00:00Z");
        var endorsed = await Issue(host, client, "Synthetic Current Office", "200000.00");
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync($"/api/policies/{endorsed.Id}/endorsements", new { insuredValue = "300000.00", effectiveDate = "2027-01-10", reason = "Synthetic future contents.", expectedVersion = 1 })).StatusCode);
        var future = await Issue(host, client, "Synthetic Future Office", date: "2027-01-10");
        var scheduled = await Issue(host, client, "Synthetic Scheduled Cancellation Office");
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync($"/api/policies/{scheduled.Id}/cancellations", new { effectiveDate = "2027-01-20", reason = "Synthetic future closure.", expectedVersion = 1 })).StatusCode);
        var immediate = await Issue(host, client, "Synthetic Cancelled Office");
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync($"/api/policies/{immediate.Id}/cancellations", new { effectiveDate = "2027-01-01", reason = "Synthetic current closure.", expectedVersion = 1 })).StatusCode);

        host.Clock.Current = DateTimeOffset.Parse(instant);
        Assert.Equal(activeCount, (await Search(client, "?status=active")).TotalCount);
        Assert.Equal(cancelledCount, (await Search(client, "?status=cancelled")).TotalCount);
        Assert.Equal(1, (await Search(client, "?status=expired")).TotalCount);
        var all = await Search(client);
        Assert.Equal(premium, all.Items.Single(item => item.Id == endorsed.Id).AnnualPremiumInForce);
        Assert.Equal(host.Clock.Current >= DateTimeOffset.Parse("2027-01-10T00:00:00Z"), all.Items.Single(item => item.Id == future.Id).CoverageHasStarted);
        foreach (var item in all.Items)
        {
            var detail = JsonNode.Parse(await client.GetStringAsync($"/api/policies/{item.Id}"))!.AsObject();
            detail.Remove("versions"); detail.Remove("movements");
            var summary = System.Text.Json.JsonSerializer.SerializeToNode(item, ApiJson.Options);
            Assert.True(JsonNode.DeepEquals(detail, summary), $"Search/detail disagree for {item.PolicyNumber} at {instant}.");
        }
    }

    [Theory]
    [InlineData("page=0", "page")]
    [InlineData("page=-1", "page")]
    [InlineData("page=abc", "page")]
    [InlineData("page=2147483648", "page")]
    [InlineData("pageSize=0", "pageSize")]
    [InlineData("pageSize=101", "pageSize")]
    [InlineData("status=unknown", "status")]
    [InlineData("status=0", "status")]
    [InlineData("status=ACTIVE", "status")]
    [InlineData("status=", "status")]
    [InlineData("status=active&status=cancelled", "status")]
    public async Task Invalid_query_returns_consistent_field_errors(string query, string field)
    {
        using var host = new ApiFactory(); using var client = host.CreateClient();
        var response = await client.GetAsync("/api/policies?" + query);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        var error = (await response.Content.ReadFromJsonAsync<ApiProblem>(ApiJson.Options))!;
        Assert.Equal(ErrorCode.VALIDATION_FAILED, error.Code); Assert.Contains(field, error.Errors.Keys);
        Assert.NotEmpty(error.TraceId);
    }

    [Fact]
    public async Task Empty_database_and_search_length_boundaries_are_explicit()
    {
        using var host = new ApiFactory(); using var client = host.CreateClient();
        var empty = await Search(client);
        Assert.Empty(empty.Items); Assert.Equal(0, empty.TotalCount); Assert.Equal(20, empty.PageSize);
        Assert.Empty((await Search(client, "?search=" + new string('a', 200))).Items);
        var invalid = await client.GetAsync("/api/policies?search=" + new string('a', 201));
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Contains("search", (await invalid.Content.ReadFromJsonAsync<ApiProblem>(ApiJson.Options))!.Errors.Keys);
    }
}
