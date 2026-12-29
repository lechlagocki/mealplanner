# MealPlanner

A private meal planner for one household, and a project for learning modern .NET, cloud, messaging and AI engineering.

The planned application covers versioned recipes, nutrition and portion logging for household members and guests, meal planning, shopping lists, and recipe import with AI-assisted extraction that the user confirms.

**Status:** foundation stage. The API has health checks only and the modules are still empty. See [current status](docs/status.md) and the [roadmap](docs/roadmap.md).

## Technology

- .NET 10 and ASP.NET Core, as a modular monolith: Households, Recipes, MealPlanning and Shopping
- PostgreSQL
- Docker Compose for local runs
- GitHub Actions for CI

React, Terraform and Azure Container Apps are planned.

## Run locally

You need Docker and Git. Create a `.env` file in the repository root with a password made of letters and digits:

```text
POSTGRES_PASSWORD=<your password>
```

Then start the application:

```bash
docker compose up --build
```

Check that the API and its database connection are ready at <http://localhost:8080/health/ready>.

## Build and test

You need the .NET 10 SDK version from `global.json`, and a running Docker engine for the integration tests.

```bash
dotnet build
dotnet test
```

## Documentation

- [Product requirements](docs/prd.md)
- [Architecture decisions](docs/adr/)
- [Development rules and commands](AGENTS.md)
- [Agent workflow](docs/agentic-sdlc.md) and [how to use it](docs/agentic-sdlc-usage.md)
