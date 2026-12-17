# Stage 2 — Architecture

**Status:** Architecture baseline completed for the Windows MVP. This document separates the implemented design from the target architecture; planned capabilities are not claimed as shipped.

## 1. Architecture goals

1. Keep the first release local-first: no hosted application backend, user account, or database is required.
2. Make desktop observation explicit and visible to the user.
3. Treat model output as untrusted data, never as executable code.
4. Keep planning separate from execution; obtain task-level approval, then revalidate every action at the executor boundary.
5. Keep the computer-control surface small and allowlisted.
6. Keep provider credentials local and encrypted for the current Windows user.
7. Make cancellation and manual intervention first-class controls.
8. Keep components replaceable so future perception, model providers, and input adapters do not require a rewrite of the UI.

## 2. Runtime and deployment context

- **Desktop UI:** WPF, C#, single interactive Windows process.
- **Target framework:** .NET Framework 4.8.1 (net481) to support Windows 10 and Windows 11 desktops.
- **Model transport:** HTTPS request/response calls to a user-configured OpenAI-compatible Chat Completions endpoint; the provider must accept image input and JSON-mode responses. No streaming inference or realtime audio/video transport is implemented.
- **Local persistence:** %LOCALAPPDATA%/AsterDesktop/settings.json; API key ciphertext uses Windows DPAPI with CurrentUser scope.
- **Speech:** Windows System.Speech recognition and synthesis; input is user-started, can redirect or stop an active task, and spoken output is user-triggered. No full-duplex model voice session is implemented.
- **Screen capture:** bounded primary-display still capture through Windows desktop APIs; initial capture requires consent and approved autonomous tasks trigger additional stills at verification checkpoints. Dimensions are capped at 1920×1080 and PNG payloads at 8 MiB.
- **Computer input:** restricted Windows SendInput mouse and keyboard calls after task-level approval, with per-action policy validation, cancellation and a five-minute action-batch deadline.
- **CI:** GitHub Actions Windows runner builds the WPF project and runs the safety-policy test project.

The task loop is bounded to 12 action batches or 15 minutes. No cloud database, telemetry pipeline, hosted orchestration server, continuous video recorder or background microphone service is part of this preview.

## 3. System context

~~~mermaid
flowchart LR
    U[User] -->|typed or spoken instruction| UI[Aster WPF desktop]
    UI -->|explicit capture request| CAP[Screen capture adapter]
    CAP -->|PNG bytes in memory| PLAN[Model planner]
    PLAN <-->|HTTPS: prompt + image / JSON plan| LLM[User-selected vision model]
    PLAN -->|untrusted AutomationPlan| SAFE[Safety policy]
    SAFE -->|validated plan| UI
    U -->|approve or decline| UI
    UI -->|approved plan only| RUN[Computer-control adapter]
    RUN -->|restricted mouse and keyboard input| OS[Windows desktop]
    UI -->|save settings| STORE[Local settings + DPAPI]
    UI -->|optional microphone input| STT[Windows speech recognition]
    STT -->|transcript| UI
~~~

**Trust boundary:** The model provider and its response are outside the local trust boundary. The model may be mistaken, manipulated by on-screen prompt injection, or return malformed actions. The application must assume every response is untrusted and independently validate it.

## 4. Component responsibilities

| Component | Responsibility | Must not do |
|---|---|---|
| MainWindow (WPF) | Own the task lifecycle, bounded observe/plan/act/verify loop, task-level approval, voice redirection, status and Stop UI | Execute model text directly or bypass local policy |
| ScreenCaptureService | Hide Aster during capture, capture bounded primary-display stills after consent/checkpoints, track image/display geometry and map screenshot coordinates to screen coordinates | Run a continuous video stream or persist screenshots |
| DesktopContextService | Build a bounded UIA outline and ephemeral IDs for visible, enabled, non-sensitive InvokePattern controls; re-check foreground window and process before invocation | Read field values, invoke password/edit/document controls, or trust stale element references |
| ModelPlannerService | Send the current goal, still image and bounded accessibility outline; parse structured actions plus an explicit completion signal | Call desktop input APIs or bypass policy validation |
| AutomationPlan / AutomationAction | Typed data contract between planner, policy, UI and executor | Carry scripts, shell commands, arbitrary URLs or executable expressions |
| SafetyPolicy | Enforce plan shape and revalidate each action type, current bounds, key allowlist, text limits and heuristic sensitive-intent checks | Treat model-provided safety claims as authorization |
| ComputerControlService | Activate the observed target window, execute locally validated SendInput actions or constrained UIA InvokePattern actions, block sensitive targets and check cancellation/deadline | Accept raw model output or execute arbitrary code |
| SettingsService | Load/save endpoint and model; protect API key with DPAPI CurrentUser | Send credentials to a hosted Aster service |
| VoiceInputService | Convert user-started speech to text; route in-task speech to redirect/stop handling | Start screen capture or execute desktop actions by itself |
| VoiceOutputService | Speak the latest assistant response locally on user request | Send speech audio to a model provider or speak without user action |
| UpdateService | Check versioned GitHub prereleases at startup/6-hour intervals when no task is executing, stream installer downloads, verify SHA-256, launch in-place elevated installer | Update portable/developer builds, bypass checksum validation or send user task data to GitHub |

## 5. Primary workflow and state transitions

~~~mermaid
stateDiagram-v2
    [*] --> Ready
    Ready --> Consent: User selects Capture & plan
    Consent --> Capturing: User accepts disclosure
    Consent --> Ready: User declines
    Capturing --> Planning: Still image and UIA outline captured
    Planning --> Validating: Structured plan received
    Validating --> Review: Initial plan is safe
    Review --> Executing: User approves bounded task
    Review --> Ready: User declines
    Executing --> Observing: Action batch completed
    Executing --> Replanning: Voice instruction received
    Executing --> Stopped: Stop / hotkey / physical takeover
    Observing --> Planning: Fresh still image captured
    Planning --> Completed: isComplete=true with no actions
    Planning --> Executing: Safe next batch available
    Planning --> Halted: No safe continuation or provider failure
    Replanning --> Capturing: Current task cancelled; new goal accepted
    Completed --> Ready
    Stopped --> Ready
    Halted --> Ready
~~~

Execution preconditions:
- The initial plan exists and has passed SafetyPolicy.Validate.
- The user accepts task-level approval for up to 12 action batches or 15 minutes.
- Each batch receives a fresh screen observation and a structured completion/continuation decision.
- Every action is revalidated against current display bounds and the allowlist immediately before dispatch.
- Stop, emergency hotkey, voice stop/redirection and physical input can cancel the active batch.

## 6. Model request and response contract

The planner sends a user instruction and a PNG screenshot as a multimodal message to the configured /chat/completions endpoint. The current JSON contract is:

~~~json
{
  "message": "Short explanation of the proposed task",
  "isComplete": false,
  "actions": [
    { "type": "click", "x": 420, "y": 280 },
    { "type": "type", "text": "Example text" },
    { "type": "press", "key": "CTRL+L" },
    { "type": "wait", "milliseconds": 500 },
    { "type": "invoke", "elementId": "e1" }
  ]
}
~~~

Constraints enforced by the current policy:
- Maximum 20 actions per plan.
- Click coordinates must fall within the captured image bounds and are mapped to the original primary-display coordinates; a display geometry change after capture invalidates the mapping.
- Text input must be 1–1000 characters and pass the current sensitive-intent term filter.
- Keyboard actions must match the explicit allowlist.
- Wait must be between 0 and 5000 milliseconds.
- Invoke must reference an ephemeral e1–e60 ID from the current foreground accessibility outline; only visible, enabled, non-sensitive controls exposing InvokePattern are eligible.
- Coordinate clicks overlapping a UIA-detected password or sensitive control are blocked; text entry is blocked when the focused UIA element is a password control or cannot be verified.
- Unknown action types are rejected.

The contract intentionally has no shell, PowerShell, filesystem, process-launch, browser-script, arbitrary URL, or plugin invocation action.

## 7. Data classification and handling

| Data | Source | Current handling | Retention |
|---|---|---|---|
| User instruction | User | In process; sent with screenshot to selected provider when planning | Not written to local history |
| Screenshot | Explicit desktop capture | PNG held in memory and sent to selected provider | Not saved by Aster |
| Model action plan | External model response | Parsed and validated; initial batch displayed for task-level approval; follow-up batches revalidated before dispatch | In memory for current session |
| API key | User | DPAPI-encrypted in local settings file; decrypted only for request | Until user removes/replaces settings |
| Endpoint and model | User | Plain local settings | Until changed |
| Voice transcript | Microphone / Windows speech recognition | Added to prompt UI; during execution can redirect or stop the active task | Not persisted by Aster |
| UIA element IDs | Current foreground window | Ephemeral IDs mapped to eligible UIA elements for the current observation only | Not persisted by Aster |

Provider-side processing and retention are governed by the configured provider's terms and settings. Aster cannot promise that a third-party provider does not retain submitted data.

## 8. Security architecture and controls

- **Credential protection:** DPAPI CurrentUser; never commit credentials or place them in source-controlled configuration.
- **Transport:** settings UI accepts HTTPS endpoints, with localhost permitted for development. Production configuration must use HTTPS and a trusted certificate.
- **Least capability:** the action contract exposes click, paste text, a narrow key allowlist, bounded wait and InvokePattern on ephemeral IDs for eligible non-sensitive foreground controls. The captured target window is reactivated before each action so the WPF workspace is not the input target.
- **Human approval:** one explicit task-level approval authorizes the bounded autonomous loop. Follow-up batches are locally revalidated before execution; unsupported and sensitive actions remain blocked.
- **Cancellation:** Stop button, global Ctrl+Alt+Pause hotkey, exact spoken stop phrases while Voice is active, voice redirection, and physical keyboard/mouse takeover cancel the current batch.
- **No ambient capture:** no background screen or microphone recording is implemented. Speech recognition starts only after the user activates Voice; speech synthesis starts only after the user activates Speak response.
- **No arbitrary execution:** no shell, scripting, file deletion, process launch, or browser DOM command is exposed.
- **Prompt injection:** visible page content is untrusted. Model instructions are not a security boundary; the local allowlist and user approval are the actual enforcement layers.
- **Sensitive workflows:** passwords, OTPs, payment actions, sending messages, destructive operations and security changes are intentionally excluded by the current prompt/policy checks. These checks are heuristic and must not be represented as comprehensive detection.

## 9. Failure handling

| Failure | Expected behavior |
|---|---|
| Missing endpoint, model or API key | Stop planning and direct the user to Settings |
| Provider timeout / HTTP error | Show a bounded error message; do not execute |
| Invalid JSON / missing response | Reject the plan; do not execute |
| Policy rejection | Clear approval path; explain rejection; do not execute |
| User declines | Return to Ready without input events |
| Cancellation / emergency stop | Cancel pending delays and stop before the next action |
| Manual cursor movement | Yield control and halt the remaining plan |
| Application exits | Dispose speech engine and cancel current operation |

## 10. Key architecture decisions

See ARCHITECTURE_DECISIONS.md. Key choices:
- WPF and .NET Framework 4.8.1 for a Windows-native MVP compatible with Windows 10/11.
- Local-first configuration and DPAPI instead of a cloud account/database.
- Provider-agnostic OpenAI-compatible endpoint rather than hard-wiring a single model vendor.
- Structured actions and allowlist instead of code generation or arbitrary tool execution.
- Still-image perception with bounded verification checkpoints; continuous video/audio streaming is deferred until a provider-specific realtime transport, consent, privacy, performance and interruption lifecycle are implemented.

## 11. Target architecture evolution

The following are planned, not implemented:
1. Introduce interfaces such as IScreenCapture, IModelPlanner, IActionPolicy, IComputerControl and IVoiceInput with dependency injection.
2. Extend the current narrow InvokePattern adapter with carefully allowlisted selection patterns, stable semantic locators, and stronger stale-element verification; keep coordinates as a fallback.
3. Extract the bounded WPF orchestration loop into a dedicated, testable state-machine service with safe retries, explicit pause/resume and structured per-action diagnostics.
4. Add provider-specific live screen capture and streaming voice only after implementing clear capture indicators, pause/stop semantics, redaction, data minimization and provider transmission controls.
5. Add an annotation overlay, multi-monitor geometry and repeatable performance benchmarks.
6. Add optional on-device models and provider adapters without changing the action contract.
7. Add accessibility acceptance, Authenticode signing, rollback/update recovery and a Windows compatibility test matrix. The versioned GitHub Release OTA update path is implemented; publisher signing and rollback remain future hardening.

## 12. Architecture exit criteria

Stage 2 is complete when:
- [x] System context and trust boundaries are documented.
- [x] Component responsibilities and allowed dependencies are documented.
- [x] Main workflow and state transitions are documented.
- [x] Model request/response contract and action constraints are explicit.
- [x] Data classification, retention and external provider boundary are explicit.
- [x] Security controls, failure paths and deferred architecture are recorded.
- [ ] The Windows CI build and tests pass.
- [ ] The design is reviewed against actual runtime behavior on Windows 10 and Windows 11.

The final two items are validation gates, not documentation tasks. They remain open until CI and real Windows testing confirm them.
