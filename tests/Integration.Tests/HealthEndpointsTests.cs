using System.Net;

using Testcontainers.PostgreSql;

namespace MealPlanner.Integration.Tests;

public sealed class HealthEndpointsTests
{
    // Nothing listens on port 1, so connections are refused.
    private const string UnreachableDatabase = "Host=127.0.0.1;Port=1;Username=nobody;Password=not-a-secret;Timeout=2";

    [Fact]
    public async Task Liveness_succeeds_when_the_database_is_unreachable()
    {
        await using var api = new ApiFactory(UnreachableDatabase);

        Assert.Equal((HttpStatusCode.OK, "Healthy"), await GetAsync(api, "/health/live"));
    }

    [Fact]
    public async Task Readiness_fails_without_details_when_the_database_is_unreachable()
    {
        await using var api = new ApiFactory(UnreachableDatabase);

        Assert.Equal((HttpStatusCode.ServiceUnavailable, "Unhealthy"), await GetAsync(api, "/health/ready"));
    }

    [Fact]
    public async Task Readiness_succeeds_when_the_database_answers()
    {
        await using var postgres = new PostgreSqlBuilder("postgres:18").Build();
        await postgres.StartAsync(TestContext.Current.CancellationToken);
        await using var api = new ApiFactory(postgres.GetConnectionString());

        Assert.Equal((HttpStatusCode.OK, "Healthy"), await GetAsync(api, "/health/ready"));
    }

    [Fact]
    public async Task Startup_fails_when_the_connection_string_is_missing()
    {
        await using var api = new ApiFactory(string.Empty);

        var exception = Assert.Throws<InvalidOperationException>(() => api.CreateClient());
        Assert.Contains("ConnectionStrings__MealPlanner", exception.Message, StringComparison.Ordinal);
    }

    private static async Task<(HttpStatusCode Status, string Body)> GetAsync(ApiFactory api, string path)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var client = api.CreateClient();
        using var response = await client.GetAsync(new Uri(path, UriKind.Relative), cancellationToken);
        return (response.StatusCode, await response.Content.ReadAsStringAsync(cancellationToken));
    }
}
