# 0004. Infrastructure as code: Terraform

- **Status:** Accepted
- **Date:** 2026-12-14
- **Related:** PRD section 7; roadmap stages 0, 3 and 6; ADR 0003

## Context

The learning plan includes Azure deployment and a later AWS portability exercise. Reusing an infrastructure-as-code skill across both providers is valuable. The project should avoid committing secrets or relying on manual infrastructure changes that cannot be reproduced.

## Options considered

1. Terraform: one declarative tool for Azure and AWS, with a consistent workflow and provider model.
2. Azure Bicep plus AWS-native IaC: more provider-native, but requires learning and maintaining separate tools.
3. Manual portal configuration: quick for a one-off experiment but difficult to reproduce, review and clean up.

## Decision

Use Terraform for Azure and AWS. Store Terraform state remotely in Azure Storage; create/bootstrap the state backend once manually and document that bootstrap procedure. Use GitHub Actions with OIDC rather than long-lived cloud credentials. Do not commit state files, plans containing secrets, `.env` files or real `*.tfvars` values. Bicep may be read for understanding but is not used to author infrastructure. Use Helm in Stage 3: the chart is first deployed, upgraded and rolled back on a local kind cluster (required), then on AKS (optional lab).

Keep provider-specific resources and modules clearly separated. Shared Terraform structure does not imply that Azure and AWS resources are identical or that application portability is automatic.

## Consequences

One tool is used across two clouds, and the Terraform skill remains useful even if the AWS stage is cut. The state backend itself needs secure access controls, retention/recovery planning and documented bootstrap steps. CI should run formatting and validation; applying changes and creating/deleting paid resources requires explicit approval.

## Revisit criteria

Revisit if Terraform licensing, provider quality, project scope or cloud-specific requirements make the tool unsuitable. Do not switch tools only to make the architecture appear more cloud-native.
