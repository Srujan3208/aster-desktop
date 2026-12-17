# Stage 7 — Evidence-based capability gap analysis

**Status:** Analysis complete; remediation priorities are ready for subsequent implementation stages. This is a clean-room comparison against publicly described desktop-assistant capabilities, not a claim about proprietary internals or an attempt to reproduce private implementation details.

**Public reference:** OpenAI, “Meet Skydive” (14 December 2026): https://openai.com/index/meet-skydive/

**Evidence inspected:** Current default-branch README, Architecture and Interaction specifications, MainWindow orchestration, ModelPlannerService, ModelGatewayClient, SafetyPolicy, ScreenCaptureService, DesktopContextService, ComputerControlService, UserInputMonitor, VoiceInputService, VoiceOutputService, SettingsService, publish script, Windows workflow and Stage 6 test results.

## 1. Executive assessment

Aster is a working Windows-native, user-supervised desktop automation foundation. Its implemented loop is: user instruction → explicit one-shot screen consent → still screenshot plus bounded foreground accessibility labels → configured vision model → locally validated action plan → explicit user approval → restricted mouse/keyboard execution → cancellation and metadata-only activity history.

The strongest foundations are local credential protection, explicit capture disclosure, allowlisted action types, plan review, emergency stop, physical-input monitoring, provider transport boundaries and Windows CI coverage.

Aster is not yet a live conversational computer-use assistant. Its current interaction is snapshot-and-plan, not continuous perception and streaming turn-taking. The biggest product gaps are real-time multimodal interaction, interruption-driven replanning, accessible element-level control, robust orchestration, operational diagnostics and a signed install/update lifecycle.

## 2. Capability comparison

Status meanings: **Implemented** = present in source; **Partial** = narrower implementation; **Missing** = no implementation found; **External gate** = real-device/provider acceptance not demonstrated.

| Capability area | Aster status | Current evidence and limitation |
|---|---|---|
| Natural-language task input | Implemented | WPF prompt composer accepts typed requests. |
| Voice input/output | Partial | Windows dictation recognition and local speech synthesis are separate user-started/user-triggered operations; no streaming voice conversation or audio-to-model transport. |
| Live screen perception | Partial | One still primary-display screenshot after consent; no continuous Windows Graphics Capture stream or frame cadence. |
| Accessibility understanding | Partial | Bounded, read-only Control View outline; no stable element targeting, UIA action execution or semantic locator fallback. Sensitive edit/document/password subtrees are excluded. |
| Model reasoning/transport | Partial | One user-configured OpenAI-compatible Chat Completions endpoint, image request and JSON response; no streaming response transport, provider failover or model-independent orchestration. |
| Action planning and review | Implemented (narrow scope) | Structured plan, local policy validation, visible action list and explicit approval. No multi-step replanning loop or persistent task state machine. |
| Mouse/keyboard control | Partial | Coordinate clicks, Unicode text and narrow shortcuts; no semantic UIA invocation or multi-monitor coordinate model. |
| User interruption | Partial | Stop button, Ctrl+Alt+Pause, cancellation token and low-level physical-input hooks. No conversational redirection that updates a running task; hook behavior needs real interactive validation. |
| Visual annotations | Missing | No screen overlay, pointer highlight, target bounding boxes or user-visible action annotations. |
| Session/activity history | Partial | Local bounded metadata-only history; no replayable task timeline, per-action trace, export or retention UI. |
| Privacy/security | Implemented baseline / partial assurance | Explicit still-capture disclosure, DPAPI CurrentUser, HTTPS/loopback restriction, no prompt/image history and bounded UIA labels. Sensitive-intent detection is heuristic, not a comprehensive security boundary. |
| Diagnostics/reliability | Partial | User-visible errors and basic status; no structured diagnostic bundle, health check, redacted support export or systematic recovery workflow. |
| Packaging and updates | Partial | Publish script copies build output; no signed MSIX, code-signing pipeline, automatic updates, repair/uninstall UX or verified clean-machine install. |
| Automated tests | Implemented baseline | Windows CI Release build and 26/26 tests passed in run #100. |
| Interactive Windows acceptance | External gate | 15 manual cases are documented but have not been executed on a physical interactive Windows desktop. |

## 3. Prioritized gaps

### P0 — Required before a trustworthy public beta

1. **Real-time perception and streaming interaction**
   - Implement user-controlled Windows Graphics Capture with explicit persistent capture indicator, pause/stop, bounded frame rate/resolution, cancellation and provider transmission disclosure.
   - Add streaming model transport and turn lifecycle only for providers that explicitly support the selected protocol; keep snapshot mode as a fallback.
   - Acceptance: user can see when capture is active, pause it immediately, and verify no frames are sent after stop or consent withdrawal.

2. **Conversational interruption and safe task replanning**
   - Replace the one-shot plan/execute flow with a serialized orchestration state machine and explicit states for observe, plan, review, execute, pause, interrupt, replan, stop and completion.
   - Accept new user instructions while running, cancel the current action at a safe boundary, summarize completed/remaining work, then request fresh approval for a revised plan.
   - Acceptance: interruption never silently executes a revised plan; every changed action sequence is reviewed again.

3. **Per-action enforcement and execution safety**
   - Revalidate every action immediately before execution, not only once before the approval dialog.
   - Add action-level timeouts, total task deadline, cancellation checks, bounded retries only for safe idempotent actions, and deterministic key/button release on every exception path.
   - Keep shell, arbitrary scripts, credential entry, financial actions, destructive actions and message submission out of the action contract.
   - Acceptance: malformed, stale, modified or over-budget actions fail closed and no later action executes.

4. **Physical Windows acceptance**
   - Run all WIN-001 through WIN-015 cases from WINDOWS_MANUAL_TEST_PLAN.md on Windows 10 and Windows 11 where available.
   - Specifically validate low-level hook lifecycle, false-positive cancellation from Aster-injected input, shutdown during active execution, DPI/scaling and multi-monitor boundaries.
   - Acceptance: attach redacted evidence and environment/commit details; do not substitute hosted CI.

### P1 — Required for a useful daily-driver experience

5. **UI Automation targeting**
   - Add a narrow, testable UIA action adapter for stable controls (for example, invoke buttons and select known controls) with a coordinate fallback.
   - Never read password or free-form field contents without a separate explicit feature and consent review.
   - Acceptance: target controls by accessible identity, verify the target belongs to the expected foreground application, and stop if the element becomes stale or ambiguous.

6. **Visual feedback and annotations**
   - Add a non-interactive, always-on-top overlay for current target, click point, progress and capture status.
   - Ensure overlay windows are excluded from captured content or clearly handled to avoid recursive capture.
   - Acceptance: users can distinguish proposed, approved, active and completed actions without relying on color alone.

7. **Provider interoperability and reliability**
   - Introduce provider capability profiles (vision input, JSON schema, streaming, context limits) and a safe adapter interface.
   - Add connection test, model capability check, explicit request-size limits, image downsampling, retry/backoff for pre-execution network requests and bounded error categories.
   - Acceptance: unsupported provider capabilities are detected before a task starts; provider failures never trigger action execution.

8. **Diagnostics and session controls**
   - Add structured local diagnostic events with redaction by construction, clear history, configurable retention and an export preview.
   - Keep prompts, screenshots, transcripts, credentials and model output excluded unless the user separately opts in to a clearly described diagnostic export.
   - Acceptance: exported support bundle contains no secrets or screen content by default.

### P2 — Required for production distribution

9. **Signed installer and update lifecycle**
   - Create a signed MSIX or similarly verifiable installer, code-signing and provenance workflow, update channel, rollback strategy and uninstall/repair path.
   - Acceptance: clean-machine install, upgrade, rollback and uninstall tests pass on supported Windows versions.

10. **Accessibility and localization**
    - Verify keyboard-only navigation, screen-reader names/roles, high contrast, text scaling and localized strings.
    - Acceptance: documented accessibility test results across supported Windows versions.

11. **Performance and scale**
    - Measure screenshot encode time, provider latency, memory, cancellation latency, CPU usage and UI responsiveness under sustained sessions.
    - Acceptance: published performance budgets with repeatable measurements on representative hardware; do not claim a concurrency figure for a single-user desktop app.

## 4. Cross-cutting engineering findings

| Finding | Evidence | Risk | Recommended action |
|---|---|---|---|
| Policy checks run before approval, not at each execution boundary | MainWindow validates the plan before review; ComputerControlService accepts a plan and executes actions | A future mutation or orchestration change could bypass the intended final guard | Inject policy into executor and validate each action immediately before dispatch. |
| Sensitive-intent policy is a term list | SafetyPolicy.ContainsSensitiveIntent uses substring matching | Misspellings, encoding, indirect requests or context can evade a heuristic | Keep it as defense-in-depth only; use capability allowlists and explicit user approval as primary controls. |
| UIA outline is descriptive, not actionable | DesktopContextService reads names only and never invokes controls | Coordinate-only automation is fragile and hard to verify | Add a separate, constrained UIA action adapter with target verification. |
| Input APIs include legacy mouse_event/keybd_event | ComputerControlService | Legacy input surface and key-state cleanup complexity | Consolidate on SendInput with typed input structures and comprehensive key/button release tests. |
| Settings persistence is not atomic | SettingsService writes settings.json directly and falls back to defaults on read errors | Interrupted writes may corrupt settings; parse errors can be hidden | Use validated versioned settings, atomic temp-file replacement, and a visible recovery path without overwriting unreadable settings. |
| Request image size is not bounded before upload | ScreenCaptureService captures full primary display into PNG; planner base64 encodes it | High-resolution displays can create large memory/network payloads and latency | Add configurable max dimensions/bytes, downsample and encode limits before provider transmission. |
| MainWindow owns UI, planning, policy, execution and lifecycle | MainWindow.xaml.cs | Harder to test state transitions and maintain safe cancellation | Extract an orchestration service/state machine and keep WPF as a view/controller. |
| Hook and shutdown behavior needs interactive evidence | UserInputMonitor uses low-level Windows hooks; MainWindow cancellation occurs on close | Hook callback and resource lifecycle can differ across desktops/elevation states | Add a dedicated Windows integration test harness and verify orderly cancellation/awaited shutdown. |
| Settings silently fall back on any load exception | SettingsService.Load catches all exceptions | User may not know settings are corrupt or DPAPI cannot decrypt a key | Distinguish missing file, invalid JSON, permission error and DPAPI failure; show safe recovery without logging secrets. |

## 5. Recommended implementation sequence

1. Harden execution boundary: per-action revalidation, task deadline, robust SendInput cleanup, settings atomicity and outbound image size limits.
2. Extract orchestration state machine and implement pause/interrupt/replan with renewed approval.
3. Build UIA element targeting and visible annotation overlay.
4. Add streaming screen/audio/provider adapters with explicit capture lifecycle and capability negotiation.
5. Complete real Windows 10/11 interactive acceptance and diagnostics.
6. Produce signed installer/update lifecycle and clean-machine release evidence.

This order prioritizes user control, safety and reliability before adding more automation power.

## 6. Stage 7 exit criteria

- [x] Compare implemented behavior against publicly documented capability categories.
- [x] Label each capability implemented, partial, missing or external-gated.
- [x] Record concrete source evidence and limitations.
- [x] Prioritize P0/P1/P2 gaps with measurable acceptance criteria.
- [x] Identify cross-cutting safety, reliability and maintainability findings.
- [x] Define a dependency-aware remediation sequence.
- [ ] Obtain real Windows manual-test evidence; this is an external acceptance gate carried forward to Stage 10/11, not something hosted CI can truthfully satisfy.

## 7. Non-claims

This analysis does not claim Aster is feature-complete, equivalent to any proprietary assistant, safe for unattended operation, or ready for public release. It documents the observed source state and the work required to reach a dependable, independently branded product.
