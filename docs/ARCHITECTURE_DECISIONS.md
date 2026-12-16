# Architecture Decision Records

This document records the principal decisions for Aster Desktop. Decisions describe the current MVP unless marked as a target.

## ADR-001 — Windows-native desktop client

- **Status:** Accepted
- **Decision:** Use WPF and C# targeting .NET Framework 4.8.1.
- **Reason:** Native Windows desktop integration, mature WPF controls, and compatibility with Windows 10/11.
- **Trade-off:** The legacy framework constrains modern .NET APIs and packaging options. Revisit only if a measured need justifies a migration.

## ADR-002 — Local-first, no hosted backend

- **Status:** Accepted for MVP
- **Decision:** Keep settings and orchestration local; do not add an account service or database.
- **Reason:** Reduce infrastructure, data collection, operational complexity and credential exposure.
- **Trade-off:** No cross-device sync, centralized history or remote management.

## ADR-003 — User-supplied model endpoint

- **Status:** Accepted for MVP
- **Decision:** Use a configurable OpenAI-compatible vision Chat Completions endpoint.
- **Reason:** Keep provider choice flexible and avoid coupling the product to one vendor.
- **Trade-off:** Provider compatibility varies; vision input and JSON response support are required. A provider adapter abstraction is a future improvement.

## ADR-004 — Explicit still-image capture before planning

- **Status:** Accepted for MVP
- **Decision:** Capture the primary screen only after the user selects Capture & plan.
- **Reason:** Clear consent boundary and lower privacy/performance risk than ambient capture.
- **Trade-off:** The model cannot observe transitions continuously and may plan against a stale screenshot.

## ADR-005 — Structured allowlisted actions

- **Status:** Accepted
- **Decision:** Model output is parsed into a small typed action contract and validated locally.
- **Reason:** Do not execute generated code or treat model text as commands.
- **Trade-off:** Complex workflows cannot yet be expressed; extend the schema only with explicit risk review and tests.

## ADR-006 — Human approval before computer control

- **Status:** Accepted
- **Decision:** Show the complete action list and require an affirmative user confirmation.
- **Reason:** Model perception and planning can be wrong; users need an opportunity to inspect and refuse.
- **Trade-off:** More interaction than fully autonomous systems, intentionally favoring control and safety.

## ADR-007 — DPAPI CurrentUser for API-key storage

- **Status:** Accepted
- **Decision:** Encrypt the provider API key with Windows Data Protection API using CurrentUser scope.
- **Reason:** Avoid plaintext credentials and avoid a custom key-management system.
- **Trade-off:** The encrypted setting is tied to the Windows user profile and is not portable to another user or machine.

## ADR-008 — Defer continuous live perception

- **Status:** Deferred
- **Decision:** Do not implement continuous screen/audio streaming in the first MVP.
- **Reason:** Requires explicit recording indicators, granular pause/stop controls, redaction, backpressure, low-latency transport and careful provider data handling.
- **Revisit when:** The still-image flow is stable, privacy model is reviewed, and Windows runtime performance is measured.

## ADR-009 — Keep desktop execution capability narrow

- **Status:** Accepted
- **Decision:** No shell, script, arbitrary process, filesystem, browser JavaScript or plugin execution action in the MVP.
- **Reason:** Limit the impact of model mistakes, prompt injection and malformed responses.
- **Trade-off:** Users must perform high-impact or unsupported steps manually.
