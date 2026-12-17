# Stage 7 — Evidence-based capability gap analysis

**Status:** Analysis complete; remediation priorities are ready for subsequent implementation stages. This is a clean-room comparison against publicly described desktop-assistant capabilities, not a claim about proprietary internals or an attempt to reproduce private implementation details.

**Public reference:** OpenAI, “Meet Skydive” (14 December 2026): https://openai.com/index/meet-skydive/

**Evidence inspected:** Current default-branch README, Architecture and Interaction specifications, MainWindow orchestration, ModelPlannerService, ModelGatewayClient, SafetyPolicy, ScreenCaptureService, DesktopContextService, ComputerControlService, UserInputMonitor, VoiceInputService, VoiceOutputService, SettingsService, publish script, Windows workflow and Stage 6 test results.

## 1. Executive assessment

Aster now has a bounded Windows-native autonomous task loop: user instruction → explicit capture consent → initial still screenshot and bounded foreground accessibility labels → configured vision model → locally validated initial plan → task-level user approval → repeated still-image observe/plan/act/verify cycles → evidence-based completion, blocker or user interruption. The loop is limited to 12 action batches or 15 minutes and supports voice redirection/stop when user-started voice recognition is active.

The strongest foundations are local credential protection, explicit data-flow disclosure, allowlisted action types, task-level approval, per-action revalidation, SendInput control, emergency stop, physical-input monitoring, bounded capture payloads, atomic settings writes and Windows CI coverage.

Aster is not yet a live realtime computer-use assistant. It still uses request/response model calls and repeated still screenshots rather than a continuous desktop video/audio stream. The biggest remaining gaps are realtime multimodal transport, reliable UI Automation element targeting, visual annotations, pause/resume, provider interoperability, robust recovery/diagnostics, physical Windows acceptance and a signed install/update lifecycle.

## 2. Capability comparison

Status meanings: **Implemented** = present in source; **Partial** = narrower implementation; **Missing** = no implementation found; **External gate** = real-device/provider acceptance not demonstrated.

| Capability area | Aster status | Current evidence and limitation |
|---|---|---|
| Natural-language task input | Implemented | WPF prompt composer accepts typed requests. |
| Voice input/output | Partial | Windows dictation recognition and local speech synthesis remain separate; active voice recognition can redirect or stop an autonomous task, but there is no full-duplex model voice session. |
| Live screen perception | Partial | Bounded primary-display still screenshots after consent and at autonomous verification checkpoints; no continuous Windows Graphics Capture stream or frame cadence. |
| Accessibility understanding | Partial | Bounded Control View outline with ephemeral IDs for visible, enabled, non-sensitive controls exposing InvokePattern; foreground window/process and stale references are checked before invocation. No selection patterns, robust semantic locators or broad application coverage. Sensitive edit/document/password subtrees are excluded. |
| Model reasoning/transport | Partial | One user-configured OpenAI-compatible Chat Completions endpoint, image request and JSON response; no streaming response transport, provider failover or model-independent orchestration. |
| Action planning and review | Partial / implemented bounded loop | Structured plans, explicit task-level approval, up to 12 observe/plan/act/verify cycles, isComplete signal and per-action local revalidation; no durable task journal or independently testable orchestration service. |
| Mouse/keyboard control | Partial | Coordinate clicks, Unicode text, narrow shortcuts and constrained UIA InvokePattern actions; no broad semantic locator strategy or multi-monitor coordinate model. |
| User interruption | Partial | Stop button, Ctrl+Alt+Pause, physical-input hooks, spoken stop and voice-driven redirection while Voice is active; no pause/resume or live duplex turn-taking, and hooks need interactive validation. |
| Visual annotations | Missing | No screen overlay, pointer highlight, target bounding boxes or user-visible action annotations. |
| Session/activity history | Partial | Local bounded metadata-only history; no replayable task timeline, per-action trace, export or retention UI. |
| Privacy/security | Implemented baseline / partial assurance | Explicit disclosure for initial and checkpoint stills, DPAPI CurrentUser, HTTPS/loopback restriction, metadata-only history, bounded UIA labels, capture downsampling/size limit and per-action validation. Sensitive-intent detection is heuristic, not a comprehensive security boundary. |
| Diagnostics/reliability | Partial | User-visible errors and basic status; no structured diagnostic bundle, health check, redacted support export or systematic recovery workflow. |
| Packaging and updates | Partial / OTA implemented | Versioned GitHub prereleases are created by CI; installed copies check at startup and every six hours when no autonomous task is running, download the installer over HTTPS, verify SHA-256, and launch an in-place elevated Inno Setup update. Still unsigned; no independent publisher signature, delta updates, automatic rollback, repair UX or verified clean-machine/physical acceptance. |
| Automated tests | Implemented baseline | Windows CI Release build and 52/52 tests passed in run #241 (including OTA version/checksum tests). |
| Interactive Windows acceptance | External gate | 31 manual cases are documented but have not been executed on a physical interactive Windows desktop. |

## 3. Prioritized gaps

### P0 — Required before a trustworthy public beta

1. **Real-time perception and streaming interaction**
   - Implement user-controlled Windows Graphics Capture with explicit persistent capture indicator, pause/stop, bounded frame rate/resolution, cancellation and provider transmission disclosure.
   - Add streaming model transport and turn lifecycle only for providers that explicitly support the selected protocol; keep snapshot mode as a fallback.
   - Acceptance: user can see when capture is active, pause it immediately, and verify no frames are sent after stop or consent withdrawal.

2. **Realtime conversational interruption and robust task orchestration**
   - A bounded observe/plan/act/verify loop and voice redirection are now implemented. Remaining work is to extract the loop into a separately testable orchestration service, add pause/resume, preserve a durable task journal and improve progress summaries.
   - Add full-duplex voice turn-taking only through an explicitly supported realtime transport; current Windows dictation is not streaming audio to the model.
   - Acceptance: redirection cancels the old batch, the latest screen is re-observed, and no stale action executes after the new goal is accepted.

3. **Execution safety and recovery**
   - Per-action revalidation, a five-minute action-batch deadline, 15-minute task deadline, 12-batch cap, cancellation checks and SendInput-based key/button release are now implemented.
   - Remaining work: safe idempotent retry policy, robust key-state cleanup under native input failures, duplicate-plan/loop detection and additional executor fault-injection tests.
   - Keep shell, arbitrary scripts, credential entry, financial actions, destructive actions and message submission out of the action contract.
   - Acceptance: malformed, stale, modified or over-budget actions fail closed and no later action executes.

4. **Physical Windows acceptance**
   - Run all WIN-001 through WIN-020 cases from WINDOWS_MANUAL_TEST_PLAN.md on Windows 10 and Windows 11 where available.
   - Specifically validate low-level hook lifecycle, false-positive cancellation from Aster-injected input, shutdown during active execution, DPI/scaling and multi-monitor boundaries.
   - Acceptance: attach redacted evidence and environment/commit details; do not substitute hosted CI.

### P1 — Required for a useful daily-driver experience

5. **Broader UI Automation targeting**
   - A constrained InvokePattern adapter is now implemented for visible, enabled, named, non-sensitive foreground controls. It uses ephemeral e1–e60 IDs and checks the foreground HWND/process before invocation.
   - Remaining work: add carefully allowlisted selection patterns, robust semantic locators for dynamic apps, stronger post-action verification and interactive Windows coverage.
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

9. **Installer trust and recovery**
   - The versioned GitHub Release update channel, in-app download, SHA-256 verification and in-place installer handoff are implemented. Remaining work is Authenticode signing, rollback/recovery, repair UX and physical clean-machine acceptance.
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
| Per-action policy is now revalidated at the executor boundary | SafetyPolicy.ValidateAction is called immediately before every action using current primary-display bounds | The sensitive-intent filter remains heuristic; executor fault paths need more tests | Keep capability allowlists authoritative and add fault-injection coverage for native input cleanup. |
| Sensitive-intent policy is a term list | SafetyPolicy.ContainsSensitiveIntent uses substring matching | Misspellings, encoding, indirect requests or context can evade a heuristic | Keep it as defense-in-depth only; use capability allowlists and explicit user approval as primary controls. |
| UIA invocation is intentionally narrow | DesktopContextService exposes ephemeral IDs only for visible, enabled, non-sensitive InvokePattern controls and rechecks the foreground HWND/process | Dynamic or stale controls and apps without InvokePattern still require coordinate fallback | Extend with safe selection patterns and semantic verification after physical Windows testing. |
| Native input now uses SendInput | ComputerControlService uses typed mouse/keyboard INPUT structures for clicks, shortcuts and Unicode text | Native API failures and key-up edge cases still need Windows integration tests | Add native input fault-injection and physical takeover verification on Windows. |
| Settings writes are now atomic | SettingsService writes a same-directory temporary file and atomically replaces settings.json | Load still silently falls back on read/decryption errors | Add schema versioning and a visible recovery path without overwriting unreadable settings. |
| Screenshot size is now bounded | ScreenCaptureService downsamples to 1920×1080 and rejects PNG payloads above 8 MiB | High-detail captures can still exceed the byte ceiling and fail closed | Benchmark JPEG/PNG trade-offs and expose configurable image quality/size settings. |
| MainWindow owns UI, planning, policy, execution and lifecycle | MainWindow.xaml.cs | Harder to test state transitions and maintain safe cancellation | Extract an orchestration service/state machine and keep WPF as a view/controller. |
| Hook and shutdown behavior needs interactive evidence | UserInputMonitor uses low-level Windows hooks; MainWindow cancellation occurs on close | Hook callback and resource lifecycle can differ across desktops/elevation states | Add a dedicated Windows integration test harness and verify orderly cancellation/awaited shutdown. |
| Settings silently fall back on any load exception | SettingsService.Load catches all exceptions | User may not know settings are corrupt or DPAPI cannot decrypt a key | Distinguish missing file, invalid JSON, permission error and DPAPI failure; show safe recovery without logging secrets. |

## 5. Recommended implementation sequence

1. Extract the bounded task loop into a separately testable orchestration service; add pause/resume, safe retries and loop detection.
2. Build UIA element targeting and a visible annotation overlay.
3. Add provider-specific streaming screen/audio adapters with explicit capture lifecycle, cost controls and capability negotiation.
4. Complete real Windows 10/11 interactive acceptance and diagnostics.
5. Produce a signed installer/update lifecycle and clean-machine release evidence.
6. Add repeatable performance benchmarks for capture, model round trips, input latency, cancellation and task success rate.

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
