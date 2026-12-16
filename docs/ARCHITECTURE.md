# Stage 2 — Architecture

**Status:** Architecture baseline completed for the Windows MVP. This document separates the implemented design from the target architecture; planned capabilities are not claimed as shipped.

## 1. Architecture goals

1. Keep the first release local-first: no hosted application backend, user account, or database is required.
2. Make desktop observation explicit and visible to the user.
3. Treat model output as untrusted data, never as executable code.
4. Keep planning separate from execution; validate and display a complete plan before approval.
5. Keep the computer-control surface small and allowlisted.
6. Keep provider credentials local and encrypted for the current Windows user.
7. Make cancellation and manual intervention first-class controls.
8. Keep components replaceable so future perception, model providers, and input adapters do not require a rewrite of the UI.

## 2. Runtime and deployment context

- **Desktop UI:** WPF, C#, single interactive Windows process.
- **Target framework:** .NET Framework 4.8.1 (net481) to support Windows 10 and Windows 11 desktops.
- **Model transport:** HTTPS request to a user-configured OpenAI-compatible Chat Completions endpoint; the provider must accept image input and JSON-mode responses.
- **Local persistence:** %LOCALAPPDATA%/AsterDesktop/settings.json; API key ciphertext uses Windows DPAPI with CurrentUser scope.
- **Speech:** Windows System.Speech recognition and synthesis, running locally; input is user-started and spoken output is user-triggered.
- **Screen capture:** primary display, explicit one-shot capture through Windows desktop APIs.
- **Computer input:** restricted Win32 mouse and keyboard calls after explicit approval.
- **CI:** GitHub Actions Windows runner builds the WPF project and runs the safety-policy test project.

No cloud database, telemetry pipeline, hosted orchestration server, or background recording service is part of this MVP.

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
| MainWindow (WPF) | Own the interaction state, show status, capture preview, plan and approval UI, expose Stop | Execute model text directly or silently approve a plan |
| ScreenCaptureService | Capture the primary display on an explicit user request | Run continuously or persist screenshots |
| ModelPlannerService | Send the instruction and image to the configured vision endpoint; parse a structured response | Call desktop input APIs or bypass policy validation |
| AutomationPlan / AutomationAction | Typed data contract between planner, policy, UI and executor | Carry scripts, shell commands, arbitrary URLs or executable expressions |
| SafetyPolicy | Enforce action types, counts, bounds, key allowlist, text limits and basic sensitive-intent checks | Trust model-provided safety claims |
| ComputerControlService | Execute only approved, validated actions; check cancellation and report progress | Accept raw model output or execute arbitrary code |
| SettingsService | Load/save endpoint and model; protect API key with DPAPI CurrentUser | Send credentials to a hosted Aster service |
| VoiceInputService | Convert user-started local speech to text | Start screen capture or execute a task by itself |
| VoiceOutputService | Speak the latest assistant response locally on user request | Send speech audio to a model provider or speak without user action |

## 5. Primary workflow and state transitions

~~~mermaid
stateDiagram-v2
    [*] --> Ready
    Ready --> Capturing: User selects Capture & plan
    Capturing --> Planning: Screenshot captured
    Planning --> Validating: Model response received
    Planning --> Ready: Provider / parse error
    Validating --> Review: Policy accepts plan
    Validating --> Ready: Policy rejects plan
    Review --> Executing: User explicitly approves
    Review --> Ready: User declines / starts new session
    Executing --> Completed: All actions finish
    Executing --> Stopped: Stop / cancellation / manual cursor movement
    Executing --> Halted: Runtime error
    Completed --> Ready
    Stopped --> Ready
    Halted --> Ready
~~~

Execution preconditions:
- A plan exists and has passed SafetyPolicy.Validate.
- The user has reviewed the action list and selected Approve & run.
- The run has a fresh cancellation token.
- Every action is rechecked at the executor boundary in future hardening; current MVP validates the plan before the approval dialog.

## 6. Model request and response contract

The planner sends a user instruction and a PNG screenshot as a multimodal message to the configured /chat/completions endpoint. The current JSON contract is:

~~~json
{
  "message": "Short explanation of the proposed task",
  "actions": [
    { "type": "click", "x": 420, "y": 280 },
    { "type": "type", "text": "Example text" },
    { "type": "press", "key": "CTRL+L" },
    { "type": "wait", "milliseconds": 500 }
  ]
}
~~~

Constraints enforced by the current policy:
- Maximum 20 actions per plan.
- Click coordinates must fall within the primary screen bounds.
- Text input must be 1–1000 characters and pass the current sensitive-intent term filter.
- Keyboard actions must match the explicit allowlist.
- Wait must be between 0 and 5000 milliseconds.
- Unknown action types are rejected.

The contract intentionally has no shell, PowerShell, filesystem, process-launch, browser-script, arbitrary URL, or plugin invocation action.

## 7. Data classification and handling

| Data | Source | Current handling | Retention |
|---|---|---|---|
| User instruction | User | In process; sent with screenshot to selected provider when planning | Not written to local history |
| Screenshot | Explicit desktop capture | PNG held in memory and sent to selected provider | Not saved by Aster |
| Model action plan | External model response | Parsed, validated, displayed, then executed only after approval | In memory for current session |
| API key | User | DPAPI-encrypted in local settings file; decrypted only for request | Until user removes/replaces settings |
| Endpoint and model | User | Plain local settings | Until changed |
| Voice transcript | Microphone / Windows speech recognition | Added to prompt UI | Not persisted by Aster |

Provider-side processing and retention are governed by the configured provider's terms and settings. Aster cannot promise that a third-party provider does not retain submitted data.

## 8. Security architecture and controls

- **Credential protection:** DPAPI CurrentUser; never commit credentials or place them in source-controlled configuration.
- **Transport:** settings UI accepts HTTPS endpoints, with localhost permitted for development. Production configuration must use HTTPS and a trusted certificate.
- **Least capability:** the action contract exposes only click, paste text, a narrow key allowlist and bounded wait.
- **Human approval:** every plan requires an explicit confirmation dialog.
- **Cancellation:** Stop button and global Ctrl+Alt+Pause hotkey cancel the active run.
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
- Still-image perception first; continuous streaming is deferred until consent, privacy, performance and interruption behavior are designed.

## 11. Target architecture evolution

The following are planned, not implemented:
1. Introduce interfaces such as IScreenCapture, IModelPlanner, IActionPolicy, IComputerControl and IVoiceInput with dependency injection.
2. Replace coordinate-only actions with Windows UI Automation element references where stable and available; retain coordinates as a fallback.
3. Move execution into a dedicated orchestration state machine with per-action policy checks, bounded retries and structured audit events.
4. Replace legacy mouse_event / keybd_event calls with a modern input adapter and explicit key-state cleanup.
5. Add user-controlled live perception only after defining clear capture indicators, pause/stop semantics, redaction, data minimization and provider transmission controls.
6. Add optional on-device models and provider adapters without changing the action contract.
7. Add accessibility support, signed packaging, update/uninstall lifecycle and Windows compatibility test matrix.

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
