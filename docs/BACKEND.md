# Stage 5 — Local backend and model gateway

## Deployment model

Aster remains a local-first Windows application. There is no Aster-hosted backend, account system, database, telemetry endpoint, or credential relay. The user's machine owns provider configuration, the API key, request orchestration, consent, plan validation, approval, and desktop execution.

## Request path

1. The user explicitly requests a plan and accepts the screen-capture disclosure.
2. The desktop app captures one still image and obtains a bounded, read-only foreground UI Automation outline.
3. `ModelPlannerService` builds the provider-neutral planning prompt and Chat Completions payload.
4. `ModelGatewayClient` validates the configured endpoint, attaches the user's bearer key, sends HTTPS, honours cancellation, and reads a bounded response.
5. The planner validates the response envelope and parses an untrusted `AutomationPlan`.
6. The existing local safety policy validates every action and the user must explicitly approve before execution.

## Gateway controls

- Remote endpoints must use HTTPS. Plain HTTP is accepted only for loopback development endpoints.
- Provider API keys remain encrypted at rest using Windows DPAPI CurrentUser in the local settings file; the gateway receives the decrypted key only in process memory for the outbound request.
- Request timeout is 90 seconds and cancellation is propagated to the HTTP request and response stream.
- Response bodies are capped at 2 MiB, including when the server omits Content-Length.
- Non-success provider responses are converted to status-only errors. Provider response bodies are deliberately not displayed or logged because they may echo prompts or sensitive data.
- The gateway does not log prompts, screenshots, response bodies, or credentials.
- Only the configured OpenAI-compatible `/chat/completions` route is supported in this iteration. Provider-specific adapters, streaming transports, local inference, and retries are not yet implemented.

## Configuration and privacy

The user configures base URL, model identifier, and API key in Settings. Settings are stored under the current user's LocalAppData directory. API key ciphertext uses DPAPI CurrentUser. Aster does not transmit credentials to an Aster service; the key is sent directly to the user-selected model provider over the configured endpoint.

A screenshot and its accompanying instruction are sent only after explicit user action and consent. Provider-side retention and processing remain governed by the selected provider's terms and settings.

## Verification status

- Windows Actions run #97 passed the Release build and all 16 tests for the gateway/planner baseline: https://github.com/Srujan3208/aster-desktop/actions/runs/49956452793.
- Stage 6 adds more direct planner-integration and safety-policy boundary tests; their Windows CI result is tracked in `docs/REPLICA_SKILL_EXECUTION.md`.
- Real interactive Windows runtime verification against a supported provider and a local loopback-compatible test server remains pending. Follow `docs/WINDOWS_MANUAL_TEST_PLAN.md`; hosted CI cannot validate microphone permissions, desktop hooks, screen capture, WPF rendering, or real input arbitration.
- Future adapters must preserve the same credential, consent, cancellation, response-size, and no-sensitive-logging guarantees.
