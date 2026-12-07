namespace Northgate.Api.Composition;
internal static class HealthProbe
{
    public static async Task<bool> HandleAsync(string[] args)
    {
        if (!args.Contains("--health-check")) return false;
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            var response = await client.GetAsync("http://127.0.0.1:8080/api/health");
            Environment.Exit(response.IsSuccessStatusCode ? 0 : 1);
        }
        catch { Environment.Exit(1); }
        return true;
    }
}
