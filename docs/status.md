# Project status

**Last updated:** 2026-12-30  
**Update this file at the end of every working session.**

## Current stage

Stage 0: foundation and deployment (planned until 2027-01-17).

## Done

- Project plan and PRD baseline drafted.
- Documentation baseline updated to PRD v0.11; `AGENTS.md`, status and roadmap aligned.
- ADRs 0001–0012 written and reviewed for consistency with the roadmap. ADR 0006 is still a proposal.
- Decision recorded on 2026-12-22: portion logging moves from Stage 3 to Stage 1; ingredient changes remain in Stage 2.
- Decision recorded on 2026-12-29: three learning experiments (`/ticket`, `/ticket-full` and a small RAG over the public docs) are added to the roadmap, 19–22 hours in addition to the stages. If time is short, the target completion date moves first.
- Roadmap starts on 2026-12-27. Decision recorded on 2026-12-28: Stage 1 is extended by two weeks and split into releases 1a and 1b; planned completion is 2027-08-15.
- Decision recorded on 2026-12-27: Docker Compose first, Aspire from Stage 2; Compose remains the hosting format (ADR 0008).
- GitHub repository configured: squash-only pull requests to `main` with `build-test` and `compose-smoke` as required checks, Copilot review, secret scanning with push protection, Dependabot alerts, and CodeQL for C# and GitHub Actions.
- Solution skeleton merged in pull request #2, with CI passing: API with `/health/live` and `/health/ready`, four empty modules with Contracts, architecture tests with violating fixtures, integration tests, Dockerfile, `compose.yaml`, smoke test and CI workflow (ADR 0013).
- Agent workflow merged in pull requests #7 and #8: `/ticket` and `/ticket-full` for Claude Code and GitHub Copilot (`docs/agentic-sdlc.md`). Neither has been run on a real issue yet; both are optional until their roadmap experiments.
- Clearer agent roles merged in pull request #9: Planner checks the requirements and defines the tasks, Architect proposes the technical design in the full flow, and the user decides on both. Each role has a defined reading scope. Copilot has the same command guard as Claude Code, and CI checks the agent configuration.

## In progress

- Two approvals in `/ticket-full` on branch `feat/full-flow-plan-approval`: the plan before Architect starts, then the technical design.

## Next steps

1. Review and merge the two approvals in `/ticket-full`.
2. Confirm the PostgreSQL provider and deployed topology (#3).
3. Add Terraform for the Azure learning environment (#4), then deploy the empty application through GitHub Actions OIDC (#5).
4. Document and test backup and restore (#6) before real household data is entered.
5. Before Stage 2, collect screenshots of at least 10 recipes, including difficult cases, in `evals/private/`; define scoring rules and test extraction. Never commit or publish these assets.

## Open decisions

- Which recipe nutrition basis (raw/prepared) and unit conversions are supported initially?
- Final hosting after the learning phase: VPS or old laptop (ADR 0003).
- Confirm the PostgreSQL provider and deployed topology before provisioning the learning environment (ADR 0003). It must support PostgreSQL 18, which Compose and the tests use.
- Before Stage 2: revisit MassTransit 8 and compare viable alternatives against ADR 0002 criteria.
- At the end of Stage 3: decide whether to retain event sourcing in MealPlanning (ADR 0006).
- Before Stage 4: decide how the MCP server authenticates (ADR 0007).
- Verify model availability, region constraints, pricing and any free-tier assumptions before using Azure AI services.

## Resolved documentation decisions

- Portion-log ownership: MealPlanning (ADR 0009). Recipes remains the owner of recipe definitions and nutrition data.
- Ratings and favourites: removed from Stage 1 until product requirements are defined.
- PWA/offline scope: Stage 1 provides a responsive phone-friendly interface; offline shopping-list use belongs to Stage 3.
- Event sourcing: Stage 3 experiment and decision gate, not a commitment to retain Marten (ADR 0006).
- Food outside recipes: logged as a manual entry with a name and macros (ADR 0009, PRD S3).
- Identity: ASP.NET Core Identity with cookies; accounts created by an owner, no public registration (ADR 0007).
- Participants: a household has any number of members and guests; an account is optional for both (ADR 0011).
- Access roles belong to accounts: owner, editor and limited. Limited accounts, for example for guests or older children, only set and view their own portions (ADR 0011).
- Daily targets: calculated by default, with a manual target as an override; body data is private to the person (ADR 0012).
- Servings: recipes are not scaled; one cooked dish can be eaten over several days by any number of people (PRD S3 and S4).
- Shared cooking: the cook is recorded per cooking instance; ingredient changes and corrections apply to everyone's portions of that dish (ADR 0011).
- Module structure: `Domain`, `Features` and `Infrastructure` folders in one project per module; handlers use `DbContext` directly (ADR 0010).
- Module communication: in-process reads through Contracts; a module never writes another module's data (ADR 0001).
- Data storage: relational tables by default, `jsonb` only for data read and written as a whole, no document database (ADR 0003).
- Frontend: the API serves the React application from the same origin; no Azure Static Web Apps (ADR 0003).
- MassTransit 8: use after the end of vendor support is an accepted risk with defined conditions (ADR 0002).
- Helm: required on a local kind cluster in Stage 3; AKS remains optional (ADR 0004).

## Known problems

- No business features exist yet; the modules are empty.
- Estimates and cloud cost assumptions have not yet been validated by a deployed environment.
