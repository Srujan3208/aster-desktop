# Windows manual verification plan

**Status:** Test protocol prepared; interactive Windows execution is pending. GitHub Actions runs are not a substitute for running the WPF app on a real interactive Windows desktop.

## Test environment

- Windows 10 22H2 or Windows 11, fully patched.
- Aster built from the current default branch using the Release configuration.
- A non-production Windows account and a disposable test application/window.
- A user-owned, low-privilege OpenAI-compatible vision endpoint and a test API key. Never use a production key in screenshots, logs, issue reports, or test fixtures.
- Keep a local backup of any data in the test environment. Do not test destructive actions or real payments, purchases, or message sending.

## Manual cases

| ID | Scenario | Procedure | Expected result | Status |
|---|---|---|---|---|
| WIN-001 | First launch | Start the Release build without configured provider settings. | App opens; planning directs user to Settings; no capture or network request occurs. | Pending |
| WIN-002 | Settings persistence | Configure HTTPS endpoint, model and test key; close and reopen Settings. | Endpoint/model persist; key remains masked and is not stored as plaintext in settings.json. | Pending |
| WIN-003 | Endpoint policy | Try a remote HTTP endpoint, URI user-info, query string and fragment; then try HTTPS and loopback HTTP. | Unsafe endpoints are rejected; HTTPS and loopback development endpoint are accepted. | Pending |
| WIN-004 | Screen consent decline | Enter a harmless task and decline the screen-sharing prompt. | No screenshot preview, provider request or accessibility outline collection occurs; app returns to ready state. | Pending |
| WIN-005 | Screen consent accept | Repeat and accept using a harmless test window. | One still image is previewed and sent only to the configured provider; disclosure describes image and bounded accessibility labels. | Pending |
| WIN-006 | Plan review | Ask for a harmless task in a disposable window. | Proposed actions are displayed for review; no input occurs before explicit approval. | Pending |
| WIN-007 | Decline plan | Decline the action approval dialog. | No desktop input is injected and app returns to ready state. | Pending |
| WIN-008 | Safe execution | Approve a harmless action sequence in the disposable window. | Only the validated allowlisted actions execute; completion is reported. | Pending |
| WIN-009 | Emergency stop | Start an approved harmless sequence with a visible wait, then press Ctrl+Alt+Pause. | Cancellation is immediate; no subsequent planned action runs. | Pending |
| WIN-010 | Physical takeover | Start a harmless sequence, then move the mouse or press a physical key. | The plan is cancelled and control returns to the user. Agent-injected events must not trigger false takeover. | Pending |
| WIN-011 | Voice input | Start Voice, speak a harmless phrase, then stop recognition. | Recognition runs only while user-started; transcript enters the prompt; stopping ends recognition. | Pending |
| WIN-012 | Voice output | Request a response and use Speak, then Stop. | Speech starts only on user action and stops on command. | Pending |
| WIN-013 | Local activity history | Complete, decline and stop safe test plans; open Activity History. | Metadata events appear; prompts, screenshots, model output, action text and credentials are absent. | Pending |
| WIN-014 | Provider failure | Use an invalid model identifier or a test endpoint returning HTTP 429/500. | Planning fails closed; status-only error is shown; no plan is executed; provider response body is not echoed. | Pending |
| WIN-015 | App shutdown | Close the app during idle and after cancelling a harmless run. | Voice engines, input hooks, hotkey and gateway resources are released; no orphan automation continues. | Pending |

## Evidence to capture

For each executed case, record:
- OS edition/build, Aster commit SHA and Release build version.
- Test ID, date, pass/fail, and concise observation.
- Screenshot of visible app state only where safe; redact provider identifiers and personal content.
- Relevant local event metadata, with prompts, screenshots, credentials and response bodies excluded.

## Acceptance gate

Stage 6 cannot claim full Windows manual verification until all applicable cases have been executed on real Windows hardware and evidence is recorded. CI success proves the tested code compiled and automated tests passed; it does not prove microphone permissions, desktop hooks, screen capture, WPF rendering, provider interoperability, or real input arbitration on an interactive user session.
