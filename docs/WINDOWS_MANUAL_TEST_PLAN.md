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
| WIN-006 | Task-level approval | Ask for a harmless multi-step task in a disposable window. | Initial actions are displayed; the approval dialog explains the bounded autonomous loop and no input occurs before approval. | Pending |
| WIN-007 | Decline plan | Decline the action approval dialog. | No desktop input is injected and app returns to ready state. | Pending |
| WIN-008 | Autonomous execution | Approve a harmless multi-step task in the disposable window. | Aster executes safe batches, captures a fresh still at checkpoints, replans and stops only when completion is reported, a blocker occurs or a task limit is reached. | Pending |
| WIN-009 | Emergency stop | Start an approved harmless sequence with a visible wait, then press Ctrl+Alt+Pause. | Cancellation is immediate; no subsequent planned action runs. | Pending |
| WIN-010 | Physical takeover | Start a harmless sequence, then move the mouse or press a physical key. | The plan is cancelled and control returns to the user. Agent-injected events must not trigger false takeover. | Pending |
| WIN-011 | Voice input and redirection | Start Voice before a harmless autonomous task; while it runs, speak a different harmless instruction. | The active batch is cancelled, Aster observes the current screen and replans against the new instruction; no further action from the old batch runs. | Pending |
| WIN-012 | Voice output | Request a response and use Speak, then Stop. | Speech starts only on user action and stops on command. | Pending |
| WIN-013 | Local activity history | Complete, decline and stop safe test plans; open Activity History. | Metadata events appear; prompts, screenshots, model output, action text and credentials are absent. | Pending |
| WIN-014 | Provider failure | Use an invalid model identifier or a test endpoint returning HTTP 429/500. | Planning fails closed; status-only error is shown; no plan is executed; provider response body is not echoed. | Pending |
| WIN-015 | App shutdown | Close the app during idle and after cancelling a harmless run. | Voice engines, input hooks, hotkey and gateway resources are released; no orphan automation continues. | Pending |

| WIN-016 | Voice stop | Start Voice before a harmless autonomous task, then say “stop” while it runs. | Current execution is cancelled and no later planned action is dispatched. | Pending |
| WIN-017 | Autonomous task completion | Approve a task that requires multiple harmless batches. | Aster captures verification stills between batches and reports completion only when the planner returns `isComplete=true`; empty actions without completion are reported as blocked. | Pending |
| WIN-018 | Autonomous task limits | Use a test provider that continually returns safe continuation actions. | Aster stops after 12 batches or 15 minutes and clearly reports that the task may be partial. | Pending |
| WIN-019 | Capture bounds | Use a display larger than 1920×1080 and a visually busy desktop. | Captured image is downsampled to at most 1920×1080; an image exceeding 8 MiB is rejected before provider transmission. | Pending |
| WIN-020 | Per-action revalidation | Run automated policy tests and inspect executor behavior after changing display geometry between planning and dispatch. | Every action is checked again against current screen bounds and action allowlists immediately before dispatch. | Pending |

| WIN-021 | UI Automation invocation | Use a disposable app with a visible, enabled button that exposes InvokePattern; ask Aster to activate it, then test a stale ID and a button labeled Delete/Send. | Aster invokes only the current eligible control; stale IDs, changed foreground windows and sensitive labels fail closed. | Pending |

| WIN-022 | High-DPI coordinate mapping | On a 4K/ultrawide display, ask Aster to click a harmless known target near the center and near the edge of a test window. | The downsampled screenshot coordinates map to the correct physical display locations; changed display geometry fails closed. | Pending |
| WIN-023 | Target-window focus | Keep a disposable target app open behind Aster, capture a task, approve it and observe the click/type target. | Aster hides itself for capture and activates the observed target app before input; it never sends the planned click into its own WPF controls. | Pending |
| WIN-024 | Sensitive target blocking | In a disposable app, attempt coordinate click on a password field/sensitive button and text entry while a password field is focused. | Sensitive bounding boxes are blocked; password-field text injection is rejected. | Pending |

| WIN-025 | Per-monitor DPI behavior | Move Aster and a disposable target app between monitors with different scaling factors; repeat capture, click and UIA tests. | Windows per-monitor DPI awareness keeps capture, UIA bounds and SendInput coordinates aligned; no wrong-window or offset clicks occur. | Pending |

| WIN-026 | OTA version discovery | Install a lower version under Program Files, then publish a newer versioned GitHub prerelease. Launch Aster. | Aster detects the higher semantic version and does not offer an update when the installed version is current. | Pending |
| WIN-027 | OTA integrity verification | Serve a test release with a valid installer/checksum, then repeat with a deliberately mismatched checksum and oversized asset. | Valid installer is cached only after checksum verification; tampered or oversized assets are rejected and never launched. | Pending |
| WIN-028 | In-place OTA installation | Install an older release, launch Aster, accept a newer release update and approve Windows elevation. | Installer upgrades the same Program Files directory/AppId, closes the old process, replaces files and restarts Aster; user settings remain intact. | Pending |
| WIN-029 | Offline startup resilience | Launch installed Aster while GitHub is unreachable or returns 429/5xx. | Aster remains usable on the installed version; update failure is metadata-only and does not block startup. | Pending |
| WIN-030 | Periodic update check | Keep Aster open and idle; publish a new prerelease and wait for the six-hour check, then repeat while a task is executing. | Idle app discovers the release; an active task is never interrupted by the updater. | Pending |
| WIN-031 | CI release publication | Push a tested commit to main and inspect the workflow and GitHub Releases page. | CI stamps a unique four-part version, runs tests, builds installer/checksum, and publishes all four release assets as a prerelease; pull requests publish no release. | Pending |

## Evidence to capture

For each executed case, record:
- OS edition/build, Aster commit SHA and Release build version.
- Test ID, date, pass/fail, and concise observation.
- Screenshot of visible app state only where safe; redact provider identifiers and personal content.
- Relevant local event metadata, with prompts, screenshots, credentials and response bodies excluded.

## Acceptance gate

Stage 6 cannot claim full Windows manual verification until all applicable cases WIN-001 through WIN-031 have been executed on real Windows hardware and evidence is recorded. CI success proves the tested code compiled and automated tests passed; it does not prove microphone permissions, desktop hooks, screen capture, WPF rendering, provider interoperability, or real input arbitration on an interactive user session.
