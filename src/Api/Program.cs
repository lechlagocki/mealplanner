using MealPlanner.Api.Health;
using MealPlanner.Modules.Households;
using MealPlanner.Modules.MealPlanning;
using MealPlanner.Modules.Recipes;
using MealPlanner.Modules.Shopping;

using Microsoft.AspNetCore.Diagnostics.HealthChecks;

using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("MealPlanner");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'MealPlanner' is missing. Set ConnectionStrings__MealPlanner or use user-secrets.");
}

builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));

builder.Services
    .AddHouseholdsModule()
    .AddRecipesModule()
    .AddMealPlanningModule()
    .AddShoppingModule();

const string ReadyTag = "ready";
builder.Services.AddHealthChecks()
    .AddCheck<PostgresReadinessCheck>("postgres", tags: [ReadyTag], timeout: TimeSpan.FromSeconds(5));

var app = builder.Build();

// Liveness runs no checks: a database outage must not make the host restart the API.
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains(ReadyTag) });

app.Run();
