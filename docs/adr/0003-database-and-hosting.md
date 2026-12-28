# 0003. Database and hosting strategy

- **Status:** Accepted, with provider/topology verification before deployment
- **Date:** 2026-12-14
- **Related:** PRD section 7; roadmap stages 0 and 6; ADRs 0004 and 0008

## Context

The Azure budget alert is 17 EUR/month; this is an alert, not a hard spending cap. The project should provide practical cloud-learning experience and then run cheaply for years. The application should remain deployable without Azure after the learning phase.

## Options considered

1. Use managed PostgreSQL in every environment: operationally simple, but potentially more expensive in Azure.
2. Run PostgreSQL in a container everywhere: portable and inexpensive, but the project must own availability, backups, upgrades and recovery for the deployed database.
3. Use local containerized PostgreSQL, a low-cost managed provider during the Azure learning phase, and a documented self-hosted option later: balances learning, cost and portability.

## Decision

Use PostgreSQL everywhere, with pgvector introduced only when a later-stage requirement needs it.

- Local development: PostgreSQL in Docker Compose (ADR 0008).
- Learning phase: the current target is Azure Container Apps for the API (and the Stage 2 worker), and Neon Free as the proposed managed PostgreSQL provider. Verify current availability, limits, terms, networking and pricing before relying on this topology. Azure Database for PostgreSQL is reserved for short-lived labs unless the cost/operational assessment changes.
- Frontend: the API serves the built React application from the same origin in every environment. This avoids cross-site cookies and CORS and matches the later Compose deployment. Azure Static Web Apps is not used: on its default domain, API cookies would be cross-site, and linking a Container App as its backend requires the paid Standard plan. During local development, the Vite dev server proxies API requests.
- Supporting Azure services during the learning phase: Service Bus Standard and Blob Storage from Stage 2; Key Vault and Application Insights/telemetry as needed. Use scale-to-zero where appropriate, but do not assume every supporting service has zero idle cost.
- After the learning phase (planned around August 2027): run the same Docker Compose application on a low-cost VPS or an old home laptop running Linux, potentially with Tailscale. The final choice remains open and must consider whether guests can reach the application (ADR 0011).
- Learning labs (AKS/Helm, Redis, AI Search, Cosmos DB and AWS import) are provisioned from IaC, used for a bounded period, and destroyed afterwards.

Before the first cloud deployment, document the actual topology, network access, secret flow, backup ownership and expected monthly cost. Do not run PostgreSQL as an ordinary ephemeral application container in Azure Container Apps for persistent production data.

### Relational tables and JSON

- Relational tables are the default. Anything that is filtered, joined or summed (recipes, ingredients, macros, portions) is stored in tables and columns.
- Use `jsonb` only for data that is read and written as a whole: raw model output, import drafts and optional snapshot details.
- Sparse values such as micronutrients, if ever added, are stored as rows (ingredient, nutrient, amount, unit). A missing row means unknown, not zero.
- Do not add a separate document database to the application. It would add a second backup, extra cost and no shared transaction, with no benefit at this scale. The Cosmos DB lab is for learning only.

## Consequences

Frontend and API are deployed together in one image, so a frontend-only change redeploys the API, and the first page load after scale-to-zero waits for the API to start.

Core application behaviour must not depend on Azure-only services. Use provider abstractions at genuine infrastructure boundaries, but do not build multiple providers before there is a concrete need. Backups and a tested restore procedure are required in every hosting variant, including database and uploaded files. Switching the final deployment is estimated at about one project week, subject to the selected host and storage provider.

Two scale-to-zero risks must be checked before Stage 2: continuous outbox or SQL-transport polling can keep the Neon database awake and use up its free compute allowance, and an outbox publisher hosted in the API stops while the API is scaled to zero.

The 17 EUR Azure budget alert does not guarantee that the expected 14–19 USD/month estimate (recorded in the initial assessment) will stay below that threshold. Recheck prices, exchange rates, model usage and service configuration before deployment; configure alerts and resource cleanup.

## Revisit criteria

Revisit before deploying real household data, if the proposed PostgreSQL provider's free tier/limits change, if networking or latency is unacceptable, or before choosing final hosting after the learning phase.
