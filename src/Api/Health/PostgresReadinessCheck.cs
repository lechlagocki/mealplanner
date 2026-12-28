using Microsoft.Extensions.Diagnostics.HealthChecks;

using Npgsql;

namespace MealPlanner.Api.Health;

internal sealed class PostgresReadinessCheck(NpgsqlDataSource dataSource) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var command = dataSource.CreateCommand("SELECT 1");
            await command.ExecuteScalarAsync(cancellationToken);
            return HealthCheckResult.Healthy();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // The description is logged, so it carries only an error code, never the exception message.
            var reason = (exception as NpgsqlException)?.SqlState ?? exception.GetType().Name;
            return new HealthCheckResult(context.Registration.FailureStatus, $"PostgreSQL check failed: {reason}.");
        }
    }
}
