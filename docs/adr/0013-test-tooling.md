# 0013. Test tooling and build quality gates

- **Status:** Accepted
- **Date:** 2026-12-29
- **Related:** roadmap stage 0; ADRs 0001, 0008 and 0010; AGENTS.md architecture, testing and dependency rules

## Context

ADRs 0001 and 0010 rely on architecture tests. The modules are still empty, so a rule that never finds anything would look the same as a rule that works. The project also needs a test framework, real PostgreSQL in tests and a policy for vulnerable packages.

## Options considered

1. Architecture rules:
   - Reflection only: no package, but it cannot see dependencies inside method bodies.
   - NetArchTest.Rules: small, but the last release is from 2021.
   - ArchUnitNET: reads compiled code, is maintained and uses Apache-2.0.
2. Domain purity:
   - Deny-list of known packages: simple, but every new package is allowed until someone adds it.
   - Allow-list: a new package is rejected by default.
3. Test runner: xUnit v3 on Microsoft.Testing.Platform needs one package. The older VSTest runner needs two more.

## Decision

- **Tests** use xUnit v3 on Microsoft.Testing.Platform (selected in `global.json`) with its built-in assertions. Integration tests use `WebApplicationFactory` and Testcontainers with the PostgreSQL version from `compose.yaml`.
- **Architecture rules** use ArchUnitNET to read dependencies. The rules are plain functions in `tests/Architecture.Tests`:
  - A module uses another module only through its Contracts. Contracts use only Contracts.
  - `Domain` may use only its own `Domain` namespace and the .NET base class library. The library is recognised by assembly, not by namespace, so a package cannot pass by using a `System` namespace.
  - The registration class is the only public type of a module implementation.
  - Module projects reference only Contracts projects. This is read from the project files, because the compiler drops unused references.
  - Every directory in `src/Modules` is covered by the rules.
- **Every rule has a proof.** `tests/Architecture.Tests.Fixtures` breaks the rules on purpose, and `RuleProofTests` expects exactly those violations. A new or changed rule needs a fixture that breaks it.
- **Namespaces follow folders**, because the rules find layers by namespace. IDE0130 is an error in `.editorconfig` and fails `dotnet build`.
- **Packages** have exact central versions and lock files; CI and the Docker build restore in locked mode. High and critical advisories fail the restore. Low and moderate advisories, and unavailable audit data, are warnings.

## Consequences

- `Domain` cannot use Contracts, not even those of its own module. Shared domain types would need a new decision.
- A newly published high advisory can break the build without a code change. This is intended.
- Each project has a `packages.lock.json` that changes together with its packages.
- Integration tests and the Compose smoke test need Docker.
- Known gap: ArchUnitNET does not report a package type that appears only in a `catch` clause and is not used further. Calls to that package are still reported.

## Revisit criteria

Revisit if ArchUnitNET is no longer maintained or does not support the current .NET version, if `Domain` needs a shared library, or if advisories without a fix block the build repeatedly.

## Implementation notes

Checked on 2026-12-29 with temporary changes that were not committed:

| Change | Result |
|---|---|
| `HttpContext` in `Recipes/Domain` | Domain test fails |
| Reference from Recipes to the MealPlanning implementation, unused and used | Project reference test fails; when used, the boundary test fails too |
| Extra public type in Recipes | Public type test fails |
| New directory in `src/Modules` | Coverage test fails |
| Rules weakened in five ways | `RuleProofTests` fails each time |
| Namespace that does not match its folder | `dotnet build` fails with IDE0130 |
| Packages with a critical (log4net 2.0.8) and a high (Newtonsoft.Json 12.0.1) advisory | Restore fails with NU1904 and NU1903 |
| Packages with a moderate (System.IdentityModel.Tokens.Jwt 6.5.0) and a low (Microsoft.Identity.Client 4.60.0) advisory | Build succeeds with NU1902 and NU1901 warnings |
| PostgreSQL volume mounted at the path used before version 18 | Smoke test fails |
| Readiness endpoint that does not check the database | Smoke test fails |
