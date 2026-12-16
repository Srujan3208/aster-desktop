# Threat Model — Aster Desktop MVP

## Assets

- Provider API key.
- User-visible desktop contents captured in a screenshot.
- User's active Windows session and applications.
- User-entered instructions and model-generated action plans.
- Integrity of the local Aster binary and settings.

## Trust boundaries

1. **User ↔ desktop application:** UI input and approval are trusted as deliberate user actions, but accidental clicks remain possible.
2. **Application ↔ model provider:** instruction, screenshot and API key cross a network boundary. The provider is not controlled by Aster.
3. **Model output ↔ local executor:** all returned content is untrusted, even when it is valid JSON.
4. **Aster ↔ Windows desktop:** input events affect the user's active session and can have consequences outside Aster's visibility.

## Threats and mitigations

| Threat | Current mitigation | Residual risk / required follow-up |
|---|---|---|
| API key disclosure | DPAPI CurrentUser; key not committed | Key is decrypted in process memory during calls; avoid logging request headers and add secret-safe diagnostics |
| Screenshot contains private information | Capture is explicit; no local screenshot history | User may not notice sensitive content; add pre-send preview confirmation and optional region capture/redaction |
| Provider retains screenshot | Provider is configured by user and transmission is explicit | Provider retention is outside Aster's control; disclose this before first use |
| Prompt injection in visible page | Model told to treat tasks cautiously; local allowlist; approval | Model may still propose misleading but allowed clicks; add per-action rationale and revalidation against fresh screen |
| Malformed or malicious model output | JSON parse and SafetyPolicy validation | Schema parsing is not yet a fully strict schema; add strict deserialization, null/unknown-field handling and adversarial tests |
| Dangerous keyboard shortcut | Explicit shortcut allowlist | Some allowed shortcuts can still cause side effects depending on focused app; consider per-action confirmation tiers |
| User moves mouse during run | Cursor movement check halts after an action | Does not detect all keyboard/mouse interaction or reliably interrupt an in-flight native input sequence; add a robust input ownership/interruption design |
| App or provider hangs | HTTP timeout and cancellation token | UI cancellation and HTTP cancellation need Windows runtime tests; add bounded retries only for idempotent planning calls |
| Local settings tampering | DPAPI protects confidentiality of key | Other settings are plain JSON; validate endpoint and model on load and save; consider ACL and integrity protections |
| Compromised local process | No elevated privileges requested | Malware running as the same user may inspect process memory or inject input; Aster is not an endpoint security boundary |

## Security invariants

- A model response never directly invokes a Windows API.
- No plan executes before local validation and explicit approval.
- The executor only accepts the typed allowlisted action model.
- No credentials are embedded in source, logs or repository configuration.
- Screen capture is initiated by the user, not a background loop.
- Stop/cancel must prevent the next action from starting.

## Required hardening before a public binary release

1. Add a first-use disclosure for screenshot transmission and provider retention.
2. Add strict schema validation and adversarial model-output tests.
3. Revalidate each action at execution time and ensure cancellation is checked between every native input event.
4. Replace legacy input calls with a modern adapter that always releases pressed keys/buttons in finally.
5. Add robust manual-intervention detection beyond cursor position.
6. Add sensitive-screen warning, region capture and optional redaction.
7. Review logs and exception surfaces to ensure secrets and screenshot data are never recorded.
8. Run a Windows 10/11 threat-focused test matrix and sign the release binary.
