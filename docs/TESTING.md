# Stage 6 — Testing

**Status:** Automated test gate complete on Windows CI. Interactive desktop acceptance cases are documented but require execution on a real Windows user session; hosted CI is not evidence for those cases.

## Automated test coverage

The xUnit suite covers:

### Model gateway
- Reject non-loopback HTTP endpoints before sending a request.
- Reject endpoint URI user-info, query strings and fragments.
- Send bearer authorization to the configured Chat Completions endpoint.
- Do not expose provider response bodies in errors.
- Enforce the 2 MiB provider response limit.
- Honor an already-cancelled token before making a network request.

### Model planner integration
- Construct a multimodal request with the instruction, bounded accessibility outline and PNG data URL.
- Parse a valid Chat Completions response into an action plan.
- Reject malformed or empty provider envelopes.
- Reject unknown action properties instead of silently ignoring them.

### Safety policy
- Accept an in-bounds click and reject out-of-bounds coordinates.
- Reject sensitive/high-impact text and text longer than 1,000 characters.
- Reject unknown action types, unexpected fields and unsupported shortcuts.
- Enforce the 20-action maximum and 0–5,000 ms wait bounds.
- Reject missing messages and null action entries.
- Accept explicitly allowlisted shortcuts case-insensitively.

## Windows CI evidence

- Windows Actions run #97: Release build passed; **16/16 tests passed** for the Stage 5 gateway baseline.
  - https://github.com/Srujan3208/aster-desktop/actions/runs/49956452793
- Windows Actions run #99: Release build passed; **19/19 tests passed** after planner integration tests.
- Windows Actions run #100: Release build passed; **26/26 tests passed**, zero failures and zero skips, after expanded safety-policy coverage.
  - https://github.com/Srujan3208/aster-desktop/actions/runs/49956642386
- Windows Actions run #101 and #102 passed after the test protocol and stage documentation were added.
- CI workflow: `.github/workflows/windows-build.yml`, runs on `windows-latest`.

Run locally on Windows:

```powershell
dotnet restore
dotnet build src/Aster.Desktop/Aster.Desktop.csproj --configuration Release
dotnet test tests/Aster.Desktop.Tests/Aster.Desktop.Tests.csproj --configuration Release
```

## Interactive Windows acceptance

The manual cases are in [WINDOWS_MANUAL_TEST_PLAN.md](WINDOWS_MANUAL_TEST_PLAN.md). They cover first launch, DPAPI settings persistence, endpoint validation, screen consent accept/decline, plan review, safe execution, emergency stop, physical takeover, voice input/output, local history, provider errors and shutdown cleanup.

**Not yet executed:** These require a real interactive Windows desktop with a microphone/audio device, display, and a test provider. Do not mark them passed based on hosted CI. Record OS build, commit SHA and evidence for each case when executed.

## Scope and limitations

This stage verifies the tested code compiles on a Windows runner and that automated gateway/planner/policy tests pass. It does not prove:
- WPF visual correctness or accessibility on a physical device.
- Screen capture and consent behavior across display configurations.
- Low-level keyboard/mouse hook behavior in elevated or secure desktops.
- Microphone and speaker behavior on the user's installed language packs/devices.
- End-to-end interoperability with the user's real provider credentials.
- Continuous screen streaming, full-duplex voice, annotations or mid-task redirection (not implemented).

The interactive acceptance gap is retained as a release gate for the later launch/deploy stages.
