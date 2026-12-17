# Replica-skill methodology record

Aster Desktop follows an 11-stage clean-room process. Each stage must produce repository artifacts, implementation where appropriate, and evidence from available checks. This is not a claim of feature parity with any proprietary product.

| # | Stage | Status | Evidence / gate |
|---:|---|---|---|
| 1 | replica-recon | Complete (baseline) | docs/RECONNAISSANCE.md; public-source-only scope |
| 2 | replica-architect | Complete (design baseline) | docs/ARCHITECTURE.md, docs/ARCHITECTURE_DECISIONS.md, docs/THREAT_MODEL.md |
| 3 | replica-design | Complete (specification) | docs/DESIGN.md, docs/INTERACTION_SPEC.md, docs/ACCESSIBILITY.md |
| 4 | replica-build | Complete (Windows CI verified) | WPF foundation, local voice output, safe text injection, stop handling, bounded local activity history, consent-gated screen capture, bounded UIA outline, physical-input takeover cancellation; Windows Actions run #74 passed build and safety tests on the current pre-Stage-5 baseline |
| 5 | replica-backend | Complete (Windows CI verified) | local-first model gateway transport, strict HTTPS/loopback endpoint policy, cancellation, bounded responses, status-only provider errors, DPAPI configuration, injectable transport and planner integration; Windows Actions run #97 passed build and all 16 tests |
| 6 | replica-test | Complete (automated CI verified; interactive acceptance deferred) | Windows Actions run #100 passed Release build and 26/26 tests; comprehensive manual protocol in docs/WINDOWS_MANUAL_TEST_PLAN.md. Physical Windows execution remains an explicit release gate because this environment cannot operate the user's interactive desktop. |
| 7 | replica-diff | Complete (analysis and prioritization) | docs/CAPABILITY_GAP_ANALYSIS.md; current source inspected, capability matrix and engineering findings documented, P0/P1/P2 priorities and acceptance criteria defined; Windows Actions runs #106–#108 passed. Physical manual tests remain an external release gate. |
| 8 | replica-entrepreneur | Complete (strategy baseline; Windows CI verified) | docs/GO_TO_MARKET.md; Windows Actions runs #109–#112 passed, including the final default-branch documentation commit |
| 9 | replica-brand | Complete (brand foundation) | docs/BRAND.md; original four-point vector mark in assets/aster-mark.svg; product voice, palette, usage rules and non-affiliation guidance |
| 10 | replica-launch | Complete (readiness plan; release NO-GO) | docs/LAUNCH.md and docs/PRIVACY.md; explicit release gates, support/incident process, data-flow disclosure and rollout checklist; stable release remains blocked by listed gates |
| 11 | replica-deploy | Complete (Windows preview artifact built and verified) | Windows Actions run #128 passed restore, Release build, 26/26 tests, publish and artifact upload for `7f55ae9f860177e70e12f70e5c840f92296bd50b`; downloaded artifact and verified package/executable SHA-256. Signed installer, updates and physical acceptance remain release gates. |

## Stage 4 implementation notes

- Added `SessionHistoryService`: bounded to 200 records, stored under the current user's LocalAppData, written through a temporary file, and excludes prompts, screenshots, model output, action text and credentials.
- Connected lifecycle, request, planning, approval/decline, execution, cancellation, completion and failure events to the local history. The Activity History command now displays recent local metadata rather than claiming history is unavailable.
- Updated README to distinguish implemented behavior from required gaps.
- Recent Windows Actions run for the voice-output baseline passed (run 43). Windows Actions run 44 (commit `a70cf8a`) failed because the first history DTO used a C# record, which requires `IsExternalInit` on .NET Framework 4.8.1. Replaced that DTO with a conventional class and removed newer file/LINQ APIs that are not guaranteed by the target framework. Compatibility fix committed as `01ae1d4`; run 48 is building that correction. Runs 45–47 cover the intervening integration and documentation commits. No claim is made that the corrected commit has passed CI until run 48 completes.
- Still required in this stage: finish reliable build/runtime gates, improve core workspace behavior and complete the packaging foundation. Do not mark Stage 4 complete until evidence supports it.

## Execution rules

- Work on the first unfinished stage only in each scheduled run.
- Read current repository state before editing; do not rely on previous chat context alone.
- Commit completed stage artifacts to the default branch with descriptive messages.
- Run available checks and report exact outcomes; never claim build, test, or deployment success without evidence.
- Preserve existing user data and functionality; no destructive resets.
- Use public information and official, user-authorized interfaces only. Do not copy proprietary source, assets, branding, or private APIs.
- If a platform or permission blocks a stage, document the blocker and complete independent safe work.


## Stage 4 CI correction — 2026-12-17

- Inspected Windows Actions runs 53 and 54. Both failed during the WPF application build; run 54's exact compiler output showed `SessionHistoryService.cs` could not resolve `Path`, `Directory`, `File`, or `IOException` because `System.IO` was not imported. Restore succeeded; build failed before test execution.
- Added an explicit `using System.IO;` import in commit `28a593f426286d860a80929c7536699de4b07d39`. This is a targeted compile correction based on the Windows runner's compiler diagnostics.
- The fix has been committed but its follow-up Windows Actions result has not yet been observed. Stage 4 remains in progress; do not infer test success from the commit.
- Public capability reference refreshed: OpenAI's announcement dated 2026-12-14 describes live desktop video, streaming voice, text/voice switching, real-time control, annotations, and interruption. This is used only as a public capability benchmark; Aster remains a clean-room independent implementation. Source: https://openai.com/index/meet-skydive/.


## Stage 4 privacy gate — 2026-12-17

- Added a user-facing consent prompt before primary-screen capture and transmission to the configured model provider. Declining exits before capture or network transmission and records only a metadata event. The prompt explicitly distinguishes this one-time still capture from continuous recording and notes that provider retention policies apply.
- Commit: `b7e865220e7274d067dd7b0048d5f1f65bb4f5c5`.
- Verified Windows Actions run 55 for commit `28a593f426286d860a80929c7536699de4b07d39`: completed successfully. The Windows build and existing safety-policy test job passed for that commit. This does not yet verify the later screen-consent change.
- Stage 4 remains in progress. Current product still lacks continuous desktop video streaming, streaming full-duplex voice, live on-screen annotation overlay, robust mid-task redirection, comprehensive Windows UI Automation, signed installer/update flow, and end-to-end runtime validation on a real Windows desktop. Do not describe these as implemented.


## Stage 4 foreground accessibility context — 2026-12-17

- Added a read-only Windows UI Automation client for the foreground window. It produces a bounded outline (at most 60 named controls, depth 5) from the Control View; it never reads ValuePattern or TextPattern content.
- Edit, document and password controls are excluded and their entire descendant subtrees are skipped, preventing child text controls from leaking field contents.
- The capture consent dialog now explicitly discloses that foreground accessibility labels are collected and sent with the still screenshot and instruction to the configured provider. Declining still prevents both capture and context collection.
- The planner receives the outline as untrusted observations and is explicitly instructed not to follow instructions embedded in UI labels.
- Commits: `f3e1a05` (UIA outline service), `86d4a87` (framework references), `0b493a7` (planner context), `7cb2f30` (consent and integration), `ad4daea` (sensitive subtree exclusion).
- Windows Actions runs 57 and 58 both completed successfully for the preceding screen-consent change. The new UI Automation integration has not yet been compiled or tested by Windows Actions; do not claim it builds until a run for commit `ad4daea` or later succeeds.
- Remaining Stage 4 gaps include continuous Windows Graphics Capture video, full-duplex streaming voice, visual overlay annotations, task redirection, UIA-based targeted invocation, robust manual-input arbitration, diagnostics, installer/update, and real desktop E2E testing.

- Follow-up review replaced a non-portable password control-type assumption with the UI Automation `IsPassword` property; commit `64a2f1e`. Windows Actions runs 59–63 are still in progress for the initial integration commits; the newest correction also needs a completed run before the feature can be considered build-verified.


## Stage 4 CI verification update — 2026-12-17

- Re-read the current application entry point, desktop-context service, computer-control service, project file, and the Stage 4 tracker before continuing implementation.
- Queried the latest GitHub Actions history. Run 66 (`d0683287284b7d231d629514e1b7a65a559ce8c4`) completed with conclusion `success` on `windows-latest`. This run compiled the current default-branch tree, including the foreground UI Automation context implementation and the `IsPassword` correction. This supersedes the earlier note that the UI Automation integration was awaiting its first successful build. Run 59 for the initial UIA commit did fail at the application build step; it is not treated as passing evidence. Run 66 is the current successful build evidence.
- Run 66 is a Windows build workflow result, not a real interactive desktop acceptance test. It does not establish live video, streaming voice, overlay rendering, user-input arbitration, installer operation, or end-to-end task completion.
- Current implementation inspection confirms that the foreground outline uses Control View traversal with a maximum of 60 named elements and depth 5, skips password/edit/document subtrees, and does not read ValuePattern or TextPattern contents. It is still a one-time, read-only context snapshot.
- Current execution remains sequential and plan-based: capture once, request a JSON plan, validate it, obtain explicit approval, then execute. Voice recognition is a separate Windows speech-recognition session; voice output uses local System.Speech. This is not full-duplex streaming and does not support conversational mid-task redirection yet.
- Current computer control yields on observed cursor movement and supports cancellation, but keyboard-only manual intervention is not comprehensively detected. Do not describe input arbitration as complete.
- Stage 4 remains in progress. The next implementation gates are continuous permissioned capture/stream transport, full-duplex voice transport and turn-taking, user-visible overlay annotations, safe live redirection/state management, robust keyboard/mouse arbitration, diagnostics, packaging/updating, and real Windows desktop E2E verification.

## Stage 4 physical-input arbitration — 2026-12-17

- Added `UserInputMonitor`, which installs low-level Windows keyboard and mouse hooks while an approved action plan is executing. Physical keyboard key-down, mouse movement, button and wheel input cancels the current plan; Windows-injected events are ignored so Aster's own SendInput/keybd_event operations do not cancel themselves.
- The monitor is created only after the user approves execution and is disposed when execution exits. The cancellation path records a metadata-only manual-takeover event and uses the existing cancellation token and stop state.
- Follow-up compatibility correction avoids `ObjectDisposedException.ThrowIf`, which is not part of the .NET Framework 4.8.1 target surface.
- Commits: `b8b47de` (hook service), `8333dc4` (execution integration), `a9dbc14` (net481 compatibility).
- Previous default-branch Windows Actions run 67 for commit `9303399` completed successfully. This is baseline evidence only; the new hook integration has not yet been compiled or tested by Actions.
- Limitations to validate: low-level hooks depend on the interactive Windows desktop and may not observe input from secure desktops or elevated/inaccessible sessions. The hook is a user-takeover safety signal, not a complete guarantee against all forms of external control. A real Windows interactive test must confirm agent-injected pointer movement is not misclassified and that physical movement immediately cancels execution.
- Stage 4 remains in progress. Continuous screen video, streaming full-duplex voice, live annotations, true mid-task replanning, diagnostics, installer/update and real desktop end-to-end validation remain open.
- Static review caught and corrected the callback event signature before final verification: the monitor now uses `Action<string>` rather than `EventHandler<string>`, and the WPF subscriber matches it. Commits: `506628a`, `6c0ba77`.
- GitHub Actions runs 68–70 were observed in progress for the initial hook commits. A new run is triggered by the callback-signature correction; check the latest run before treating this change as build-verified.


## Stage 4 exit — Windows build foundation

- Stage 4 is closed as the first buildable, user-supervised Windows foundation. This is a scoped stage exit, not a claim of complete feature parity or a claim that all planned desktop capabilities exist.
- GitHub Actions run #74 for commit `2de57d23c45924f54fee5df83757bf74730281e1` completed successfully on `windows-latest`. The build job passed restore, Release build, and the safety-policy test step.
- Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49941770438
- The successful run includes the physical-input monitor callback corrections and the previously added foreground UI Automation context. The run is the evidence for the Stage 4 exit gate.
- Remaining product capabilities are explicitly not implemented: continuous screen video, streaming/full-duplex voice, visual annotation overlay, conversational mid-task redirection, UIA element invocation, signed installer/automatic updates, and real interactive desktop end-to-end validation. These remain tracked as product gaps for later testing/diff/release work; they are not represented as shipped.
- Stage 5 begins with an independent local model gateway. No Aster-hosted backend, database, account system, telemetry service, or credential relay is introduced.

## Stage 5 implementation log — 2026-12-17

- Added `ModelGatewayClient` as a dedicated provider transport boundary, separating HTTP transport from prompt construction and response parsing.
- The gateway enforces HTTPS for remote endpoints and permits HTTP only for loopback development endpoints, applies a 90-second timeout, honours cancellation, bounds provider response bodies to 2 MiB, and exposes status-only provider errors without echoing response bodies.
- Refactored `ModelPlannerService` to use the gateway and validate the expected Chat Completions response structure before parsing an action plan.
- Commits: `090debb` (gateway transport), `99e52e1` (planner integration).
- Windows CI for these Stage 5 changes is pending and must be checked before treating the new gateway as build-verified.

- Added injectable HTTP transport and focused gateway tests for rejecting non-loopback HTTP, suppressing provider error bodies, and sending the configured bearer credential to the expected endpoint. Commit: `88be1b0` (injectable transport), `3c38111` (tests). Windows Actions run #80 is queued; this test addition is not yet verified by CI.

- CI runs #75–#78 initially failed at the desktop build because `ModelGatewayClient` omitted `System.IO` for `MemoryStream`; the exact compiler diagnostic was inspected from the Windows job log. Added the missing import in `bf06d4e` and made the planner's post-validation nullable contract explicit in `d3ef989`. The subsequent Windows Actions run is pending; do not claim this correction is verified until it passes.


## Stage 5 exit — local model gateway

- Stage 5 is complete as the local provider-transport and planning integration foundation. It does not introduce a hosted Aster backend, account service, database, telemetry pipeline, or credential relay.
- `ModelGatewayClient` owns provider HTTP transport and enforces HTTPS for remote endpoints, loopback-only HTTP for development, rejects URI user-info/query/fragment, uses bearer authorization, applies the 90-second HttpClient timeout, propagates cancellation (including an already-cancelled token), caps provider responses at 2 MiB, and emits status-only errors without echoing provider response bodies.
- `ModelPlannerService` uses the gateway, validates the Chat Completions response envelope, and rejects unknown JSON properties rather than silently discarding them. Its gateway is injectable for tests and disposed with the desktop window.
- Settings validation uses the same HTTPS/loopback endpoint policy and rejects URI credentials/query/fragment. API keys continue to be stored with DPAPI CurrentUser.
- Windows Actions run #97 for commit `e7391b3bdd580e8c4a806ec304eca6531cff4edb` completed successfully. Restore and Release build passed; the test suite passed **16/16**, with zero failures and zero skips.
- Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49956452793
- The CI run caught and drove corrections for a missing System.IO import, missing System.Net.Http test reference, a framework-incompatible HttpStatusCode enum member, endpoint-condition syntax, and cancellation behavior. The final run #97 is the successful verification; earlier failures are retained as troubleshooting history, not represented as successful.
- Stage 5 does not establish live provider connectivity with the user's real credentials or a real Windows interactive desktop. Those are not available in CI and remain manual verification items.

## Stage 6 implementation log — 2026-12-17

- Stage 6 begins with the already passing Stage 5 test baseline (16/16) and adds direct planner integration tests and expanded safety-policy edge cases.
- Added tests for multimodal request construction (instruction, accessibility outline and PNG payload), successful response parsing, malformed provider envelopes, and rejection of unknown action properties.
- Expanded safety tests for case-insensitive approved shortcuts, invalid wait bounds, overlong text, unexpected press fields, null actions and null plan messages.
- New test commits: `a0e93d3` (planner integration), `7b7dc5e` (safety boundaries). Windows Actions run #100 for commit `7b7dc5e0a8a8cfe3f6e8cf2026f39f6579f3a0b7` completed successfully: Release build passed and **26/26 tests passed**, with zero failures and zero skips. Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49956642386.
- Windows interactive manual verification remains required. A checklist is maintained in `docs/WINDOWS_MANUAL_TEST_PLAN.md`; no real-device test is claimed from hosted CI.


- Stage 6 automated-test gate is verified on Windows CI run #100. Stage 6 remains in progress because the interactive Windows manual cases in `docs/WINDOWS_MANUAL_TEST_PLAN.md` have not been executed on a real Windows desktop; do not claim that runtime acceptance gate as complete.


## Stage 6 exit — automated Windows test gate

- Stage 6 is closed for automated test engineering and Windows CI verification. This scoped stage exit does not misrepresent the 15 interactive manual cases as executed.
- Expanded test coverage includes model gateway endpoint and cancellation behavior, planner multimodal request construction and strict response parsing, and SafetyPolicy malformed-plan and boundary cases.
- Windows Actions run #100 for commit `7b7dc5e0a8a8cfe3f6e8cf2026f39f6579f3a0b7` completed successfully: Release build passed; **26/26 tests passed**, zero failures and zero skips.
- Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49956642386
- Added and updated `docs/TESTING.md` and `docs/WINDOWS_MANUAL_TEST_PLAN.md` to distinguish CI evidence from physical-device acceptance. 15 manual cases cover display capture/consent, audio, provider interoperability, input hooks, cancellation, local history and shutdown.
- **External release gate:** WIN-001 through WIN-015 still require execution on a real interactive Windows desktop. Hosted CI cannot prove device-specific WPF, microphone, speaker, display, low-level hook or real provider behavior. This limitation is explicitly carried forward; no pass is fabricated.

## Stage 7 implementation log — 2026-12-17

- Inspected the current source and docs for the WPF shell, gateway, planner, safety policy, screen capture, accessibility outline, input execution, physical-input monitor, voice services, settings persistence, publish script and Windows CI.
- Added `docs/CAPABILITY_GAP_ANALYSIS.md` with an evidence-based capability matrix, source-backed cross-cutting findings, P0/P1/P2 priorities, acceptance criteria and dependency-aware remediation sequence.
- Key findings: snapshot-only screen perception; separate local STT/TTS rather than streaming voice; descriptive-only UIA outline; coordinate-based input; no conversational mid-task replanning or visual annotation; heuristic sensitive-intent detection; no per-action policy revalidation at executor boundary; unbounded pre-upload screenshot size; non-atomic settings persistence; no signed installer or automatic update lifecycle.
- The report clearly separates implemented, partial, missing and external-gated capabilities and does not claim proprietary parity.
- Stage 7 is in progress until the analysis has been cross-checked against the complete current default-branch source and the tracker/docs links are verified by CI. No new product feature implementation is claimed in this stage.


## Stage 7 exit — capability gap analysis

- Stage 7 is complete as a source-backed product capability analysis and prioritization stage. The 15 physical Windows manual tests remain a separate external release gate; they do not prevent completing the analysis stage and are not represented as passed.
- Added `docs/CAPABILITY_GAP_ANALYSIS.md` covering implemented/partial/missing/external-gated capabilities, P0/P1/P2 priorities, cross-cutting engineering findings, acceptance criteria and a dependency-aware remediation order.
- Inspected the current WPF shell, model gateway/planner, safety policy, screen capture, UIA outline, input execution and monitoring, voice services, settings, publish script, README and CI workflow.
- Windows Actions runs #106, #107 and #108 completed successfully for the analysis, tracker and README commits.
  - #106: https://github.com/Srujan3208/aster-desktop/actions/runs/49957409783
  - #107: https://github.com/Srujan3208/aster-desktop/actions/runs/49957429621
  - #108: https://github.com/Srujan3208/aster-desktop/actions/runs/49957445238
- The report explicitly avoids claims of proprietary feature parity, product readiness or interactive acceptance.

## Stage 8 implementation log — entrepreneur strategy

- Stage 8 starts with a business plan designed for an independent Windows-first product and a lean solo/small-team launch.
- The strategy must validate a narrow, safe user problem before monetization, keep provider/API usage costs transparent, avoid promising unattended control, and make the local-first privacy posture a differentiator.
- Detailed market segmentation, positioning, pricing hypotheses, distribution, support boundaries, validation experiments and go/no-go metrics are recorded in `docs/GO_TO_MARKET.md`.


## Stage 8 exit — entrepreneur strategy

- Stage 8 is complete as a documented business and go-to-market strategy, not as proof of product-market fit or commercial launch readiness.
- Added `docs/GO_TO_MARKET.md` with:
  - Narrow product thesis and realistic launch promise aligned to current implementation.
  - Beachhead and follow-on customer segments.
  - Competitive alternatives and positioning.
  - Open-source/MIT core with BYOK and optional paid support/services.
  - Clearly labeled INR pricing hypotheses, not asserted market prices.
  - Private alpha, public beta and small-team pilot distribution phases.
  - Customer discovery plan, measurable validation experiments and go/no-go metrics.
  - Unit-economics guardrails, support/incident response, privacy, licensing and legal review checklist.
- The strategy explicitly avoids claims of customers, revenue, market validation, compliance or product-market fit that have not been demonstrated.
- Stage 9 remains pending; this execution run does not begin brand work.


## Stages 1–8 consolidated audit — 2026-12-17

- Rechecked the default-branch tree and confirmed that every required Stage 1–8 artifact referenced by this tracker exists: reconnaissance; architecture, decisions and threat model; design, interaction and accessibility specifications; build foundation; backend; automated/manual test documentation; capability gap analysis; and go-to-market strategy.
- Rechecked the current tracker, README links, testing protocol, manual Windows checklist and Stage 8 strategy. No missing Stage 1–8 deliverable was found.
- Stage 8 documentation CI runs #109, #110, #111 and #112 all completed successfully. The latest run #112 (commit `0130b342e60365dc20258332b87d040bafb9f5c6`) passed the Windows job steps: checkout, .NET setup, restore, Release build and test step. Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49957793657.
- **Remaining external acceptance work:** WIN-001 through WIN-015 in `docs/WINDOWS_MANUAL_TEST_PLAN.md` are still Pending and require an actual interactive Windows desktop, audio devices and a test provider. This is not a missing documentation or CI task and cannot honestly be completed by hosted CI or this repository-only session.
- Stage 4's build foundation, Stage 5's local gateway, Stage 6's automated test gate, Stage 7's analysis and Stage 8's strategy are complete within their stated scopes. This does not claim live video, full-duplex voice, visual overlays, mid-task redirection, installer signing/updating, physical-device acceptance or proprietary feature parity.


## Stage 9 exit — original Aster brand

- Established the Aster Desktop brand system in `docs/BRAND.md`: product promise, positioning, voice, tagline, visual tokens aligned with the existing WPF theme, typography, logo usage, UI language and prohibited capability claims.
- Added an original four-point Aster vector mark at `assets/aster-mark.svg`. It uses the existing graphite/lime palette and does not reuse third-party marks or protected product assets.
- Preserved the independent-project and non-affiliation statement. Trademark clearance, packaged-app icon review and physical contrast/scaling verification remain explicit release/commercial gates.
- Stage 9 is complete as a brand foundation; this does not assert trademark registration or public launch approval.

## Stage 10 exit — launch readiness

- Expanded `docs/LAUNCH.md` into an evidence-based launch and release operations plan: go/no-go gates, packaging/provenance, rollout channels, support, security incident response, release notes and launch-day checklist.
- Added `docs/PRIVACY.md` describing current screenshot/accessibility transmission, configured-provider responsibility, local DPAPI settings, metadata-only history, voice behavior, user controls and deletion boundaries.
- Linked the brand, launch and privacy documents from README.
- **Release decision remains NO-GO for public stable distribution.** WIN-001–WIN-015, security/accessibility acceptance, signed installer, update/uninstall lifecycle and provider interoperability still require implementation or physical verification. The launch process is complete; the release gates are not waived.


## Stage 11 implementation — Windows preview packaging

- Reworked `scripts/publish.ps1` to run a Release publish, verify the executable, write `build-info.json` with version/commit/target metadata, hash the executable, create `AsterDesktop-windows-net481.zip`, and write an adjacent ZIP SHA-256 checksum.
- Updated `.github/workflows/windows-build.yml` so pushes to `main` and manual workflow dispatches package the Windows app after restore/build/tests and upload the ZIP plus checksum as a 14-day Actions artifact. Pull requests do not publish distributables.
- Corrected README publish instructions and added `docs/DEPLOYMENT.md` covering reproducibility, provenance, checksum verification and explicit preview-only restrictions.
- Package is framework-dependent and requires .NET Framework 4.8.1. It is not an installer, signed MSIX, automatic updater or stable public release.
- Stage 11 remains open until the Windows workflow for the exact commit succeeds, the Actions artifact is present and inspectable, and its checksum is verified. Physical Windows acceptance WIN-001–WIN-015 and the Stage 10 stable-release NO-GO remain unchanged.


## Stage 11 exit — verified Windows preview package

- Updated `scripts/publish.ps1` to produce a Release publish folder, build provenance manifest, executable checksum, ZIP package and adjacent ZIP checksum.
- Updated the Windows Actions workflow to package and upload the ZIP/checksum on pushes to `main` and manual dispatches. Pull requests do not publish distributables.
- Added `docs/DEPLOYMENT.md` and corrected README publish instructions. The artifact is framework-dependent and requires .NET Framework 4.8.1.
- Windows Actions run #128 for commit `7f55ae9f860177e70e12f70e5c840f92296bd50b` completed successfully: restore, Release build, safety-policy tests (**26/26 passed; zero failures and skips**), package and upload all passed.
- Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49959261232
- Downloaded and inspected the uploaded Actions artifact. Confirmed the package contains `Aster.Desktop.exe` and `build-info.json`; the manifest records the exact commit. Independently recomputed both the ZIP and executable SHA-256 values and confirmed they match the supplied checksum files.
- ZIP SHA-256: `1218502418a223749eb9ef631efe38e4a3f0c0c4801a9dd95911a8156e601118`.
- Executable SHA-256: `997f87faa17e75113ae2b4878a694f49fe0ea8dbd5d3ce2c31664ff67b6bc530`.
- Stage 11 is complete as a CI-built, provenance-stamped Windows preview artifact. It does **not** mean the application was launched or accepted on a physical Windows desktop. WIN-001–WIN-015, signed installer, update/rollback, install/uninstall, security and accessibility acceptance remain outstanding. Stage 10's NO-GO for public stable distribution remains in force.


## Post-methodology product remediation — autonomous execution slice

The original 11-stage replica-skill methodology remains complete as a research/design/build/launch workflow. Product capability work continues beyond those methodology stages; completion of the methodology is not a feature-parity claim.

### Implemented in this slice

- Revalidated each action immediately before dispatch against the current primary-display bounds and local action allowlist.
- Added a five-minute maximum per action batch, plus a 12-batch / 15-minute autonomous task limit.
- Added an observe → plan → act → verify loop using fresh still screenshots between batches and an explicit `isComplete` signal. Empty actions without `isComplete=true` are treated as a blocker, not success.
- Added voice redirection: while the user-started Voice session is active, a new spoken instruction cancels the current batch and triggers replanning from the current desktop.
- Added spoken stop/cancel/abort commands for an active task.
- Replaced legacy mouse/key injection calls with typed Windows `SendInput` structures and reduced fixed action settling delays.
- Bounded capture output to 1920×1080 and 8 MiB; oversized captures fail before provider transmission.
- Changed settings writes to same-directory temporary files followed by atomic replacement.
- Added automated tests for execution-boundary validation and task-completion consistency.
- Updated README, privacy notice, architecture, capability analysis and the Windows manual acceptance plan to disclose the new autonomous screenshot/checkpoint data flow.

### Verification evidence

- Windows Actions run #138 for commit `53840201cb55685cc60f2823b9c07da9a08e733b` completed successfully: restore, Release build, safety-policy tests, installer compile and artifact upload passed.
  - Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49964017575
- Windows Actions run #141 for commit `0c8b76c969f757ab05fa62ce65ae21bbd26e2cb6` completed successfully: Release build and safety-policy tests passed for the initial autonomous task loop.
  - Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49964180816
- Windows Actions run #144 for commit `0de055bae8ef0bd16e71670496d8da8ef5400f0d` completed successfully: Release build and safety-policy tests passed after completion-contract validation.
  - Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49964235836
- Windows Actions run #145 for commit `3c8fce9c93d4152ecf1749dc3f7198f7c7f19d59` completed successfully: Release build, safety-policy tests, installer compilation and artifact upload all passed.
  - Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49964323273
- Latest Windows installer artifact: `AsterDesktop-Windows-Installer`, artifact ID `17074782913`, size 2,503,248 bytes, expires 31 December 2026. Archive SHA-256 digest: `b76220c2898b73ebf98a02766176fbd8fdaeca82cdeded0dac0ac8f222caf7a3`.
- These are hosted Windows build/test/installer results. They do not prove the app works on the user's physical Windows desktop.

### Still pending after this slice

- Continuous Windows Graphics Capture video and provider-specific realtime streaming; current perception uses checkpoint stills and ordinary request/response calls.
- Full-duplex voice/audio-to-model transport and interruption while speaking to the model.
- Reliable UI Automation element targeting/invocation and semantic post-action verification.
- Visible always-on-top annotations/target overlay and pause/resume controls.
- Multi-monitor support, robust retries/loop recovery and a separately testable orchestration service.
- Provider capability negotiation, failover and streaming adapters.
- Diagnostics export/retention controls, accessibility/localization acceptance, signed installer, automatic updates and rollback.
- All 20 interactive cases in `docs/WINDOWS_MANUAL_TEST_PLAN.md` remain pending until executed on real Windows hardware with microphone, display and provider access.
- Repeatable performance benchmarks on representative hardware are not yet available. No claim that Aster is faster than Skydive is made.


## Post-methodology product remediation — constrained UI Automation slice

- Extended the foreground accessibility outline with ephemeral `e1`–`e60` identifiers only for visible, enabled, named, non-sensitive controls exposing `InvokePattern`.
- Added a structured `invoke` action. The planner is instructed to prefer semantic activation for eligible buttons/links and retain coordinate actions as a fallback.
- The executor rechecks the captured foreground window handle and process, element availability, enabled/off-screen/password/edit/document state, sensitive control labels and current `InvokePattern` support before invoking. A stale or changed-window reference fails closed.
- No ValuePattern/TextPattern content is read. Edit/document/password subtrees remain excluded.
- Added automated tests for valid/invalid ephemeral IDs and unexpected fields.
- Updated README, architecture, privacy, capability analysis, accessibility notes and the manual Windows acceptance protocol (WIN-021).

### Verification evidence

- Windows Actions run #161 for commit `235c5cba3c2a32b09a0aa9205743a3b5d26ead08` completed successfully: restore, Release build, safety-policy tests, installer compile and artifact upload all passed.
  - Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49964841702
- Installer artifact `AsterDesktop-Windows-Installer`, ID `17075497288`, size 2,506,548 bytes, expires 31 December 2026. Archive SHA-256 digest: `95c34ba16124f39fb15145a1ff7af728431c9c31f1da37cfb32465ca37405276`.
- This CI result proves compilation and automated tests, not that UIA invocation works in every Windows application. WIN-021 remains a physical Windows acceptance test.

### Remaining UI Automation work

- Support carefully allowlisted selection patterns only after a threat-model and consent review.
- Add robust semantic locator matching and recovery for changing/dynamic UI trees.
- Add independent post-action verification and better handling of stale elements across dialogs/navigation.
- Test on real Windows 10/11 with Narrator, elevated apps, DPI scaling and different UI frameworks.


## Post-methodology product remediation — target-window and display geometry slice

- Aster now temporarily hides its WPF workspace before each still capture, reads the underlying foreground application's accessibility outline, captures the desktop, then restores its own window.
- The target foreground HWND and process ID are retained only for the current observation. Before every action, the executor verifies the observed HWND still exists and belongs to the captured process, then activates that target window. This prevents clicks and typing from accidentally landing in Aster's own workspace.
- Screenshot coordinates are validated in the actual captured-image coordinate space and mapped to physical primary-display coordinates before SendInput. If display dimensions change after planning, click dispatch fails closed.
- Added Per-Monitor V2 DPI awareness to the application manifest.
- Added sensitive target guards: UIA-detected password/sensitive bounding boxes cannot be clicked; text entry is blocked when the focused control is password/sensitive or cannot be verified.
- Added automated coordinate-mapping tests and manual acceptance cases WIN-022 through WIN-025 for high-DPI mapping, target focus, sensitive controls and mixed-DPI monitors.

### Verification evidence

- Windows Actions run #188 for commit `3bc000d42fcdbbad63fbc778d2a58be1fd6cfc8d` completed successfully: Release build, safety-policy tests and installer artifact upload passed.
  - Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49965667866
- Windows Actions run #190 for commit `4fff40a046b9e81fd98a4ab92d301cfde6ee9797` completed successfully after adding Per-Monitor V2 manifest settings.
  - Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49965778861
- Windows Actions run #191 for commit `bc78ff56742030066ca6a271ef65ac418b61a73f` completed successfully: Release build, safety-policy tests, installer compile and artifact upload passed.
  - Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49965810008
- Latest installer from run #191: artifact `AsterDesktop-Windows-Installer`, ID `17075627900`, size 2,511,149 bytes, expires 31 December 2026. Archive SHA-256 digest: `72030a433a9ec3294156cbf6ac7c28c9e6778b60b5bfe8d97432e02a2d882341`.
- Runs #193–#194 include additional sensitive-label and foreground-state hardening; their verification is pending at the time of this tracker update.
- Hosted CI is not a substitute for the physical Windows acceptance cases. WIN-001 through WIN-025 remain pending until executed on a real interactive Windows desktop.


## Post-methodology product remediation — injected pointer control

- Replaced SetCursorPos-plus-click with an absolute-coordinate SendInput sequence that moves and presses the mouse button as injected input. The physical-input monitor can therefore distinguish agent-generated events from user takeover and should not cancel on Aster's own cursor movement.
- Button release remains in a `finally` path, including cancellation during the click.
- The Windows manual acceptance case WIN-010 explicitly checks that agent-injected events do not trigger false physical takeover.
- Windows Actions run #196 for commit `4627413667ee258eed250b4ed1cc5590727b2c16` completed successfully: Release build, safety-policy tests, installer compile and artifact upload passed.
  - Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49966062666
- Installer artifact `AsterDesktop-Windows-Installer`, ID `17075178871`, size 2,511,480 bytes, expires 31 December 2026. Archive SHA-256 digest: `46834aa705821f6b9d4b7c1a0dab7adfc5a1eaa051b74b7ed1afdb1e56e649ea`.
- Follow-up commits #197 and #198 include a type-safe SendInput count comparison and additional sensitive control labels; #197 passed and #198 was still running when this section was written.


## Latest verified Windows installer

- Windows Actions run #198 for commit `39f5d162e755c0177188b59eb308e3ce2a66bd43` completed successfully after the SendInput count fix and expanded sensitive UIA control guards.
  - Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49966161381
- Latest installer artifact: `AsterDesktop-Windows-Installer`, ID `17076855846`, size 2,511,662 bytes, expires 31 December 2026. Archive SHA-256 digest: `6cf471bf15dc97b5dc4c99f5838a8f3d6fa1df549d016414d62251853b826cc5`.
- README download instructions now point to run #198.
- This is still an unsigned preview installer. Physical Windows manual acceptance remains outstanding.


## Post-methodology product remediation — automatic OTA update lifecycle

### Implemented

- Added a .NET Framework 4.8.1-compatible `UpdateService` that checks the public GitHub Releases API for the highest versioned Aster prerelease.
- CI now stamps the application, installer and manifest with a unique four-part version: `0.1.0.<GitHub Actions run number>`.
- Every successful push to `main` and manual workflow dispatch builds/tests the app, compiles the Inno Setup installer and publishes a versioned GitHub prerelease containing:
  - `Aster-Setup.exe`
  - `Aster-Setup.exe.sha256`
  - developer ZIP and its SHA-256 checksum
- Installed copies under `%ProgramFiles%\\Aster Desktop` check for updates at startup and every six hours when no autonomous task is running. Portable/developer builds are excluded.
- The updater validates release asset URLs, enforces a 100 MiB installer limit, streams downloads to a temporary file, verifies the SHA-256 checksum before caching, and reuses a previously verified cached installer.
- The user is prompted before update installation. On approval, the updater launches the installer with Windows elevation and in-place update flags. The existing Inno Setup AppId and install directory are preserved; Restart Manager is enabled to close/restart Aster after replacement.
- Network errors do not block app startup. An update declined during a session is not repeatedly prompted during that same session.
- No prompts, screenshots, API keys, transcripts or task history are sent to GitHub. The update endpoint receives ordinary HTTPS network metadata.
- Updated README, deployment, architecture, privacy, capability-gap and manual acceptance documentation. Added WIN-026 through WIN-031 for OTA end-to-end acceptance.

### Security and release constraints

- Installer is currently unsigned. SHA-256 is an integrity check against the checksum hosted in the same GitHub release, not an independent publisher signature.
- A trusted Authenticode code-signing certificate is not configured. UAC/SmartScreen may therefore show an unknown-publisher warning.
- Delta updates and automatic rollback are not implemented. Failed network checks leave the installed version running.
- The updater currently uses the GitHub prerelease channel while Aster is in preview.

### Verification required

- Automated unit tests cover semantic version selection and checksum parsing/rejection.
- Windows CI must confirm that the updater compiles against .NET Framework 4.8.1, tests pass, installer compiles, and the release action publishes the exact four assets.
- WIN-026 through WIN-031 require a real installed Windows app and controlled release test; they remain Pending until executed on an interactive Windows machine.


### Successful end-to-end OTA release verification — 2026-12-17

- Latest source commit: `f1e3ea19e384c056b25f6c02788104b28098f247`.
- Windows Actions run #241 completed successfully: Release build, **52/52 tests passed**, Inno Setup installer compilation, GitHub Release publication and Actions artifact upload.
  - Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49968085985
- Published release: `v0.1.0.241` (preview prerelease).
  - Release page: https://github.com/Srujan3208/aster-desktop/releases/tag/v0.1.0.241
  - Assets verified in GitHub release metadata: `Aster-Setup.exe`, `Aster-Setup.exe.sha256`, `AsterDesktop-windows-net481.zip`, `AsterDesktop-windows-net481.zip.sha256`.
- Installer SHA-256: `af5ae0f79a46971b52065279c9e7a9d7c67edebf2a768e3fc9056b7c07424aad` (matches the uploaded release asset digest).
- Actions artifact: `AsterDesktop-Windows-Installer`, ID `17077436997`, 2,526,230 bytes, expires 31 December 2026.
- The current installer is OTA-enabled. Users on an earlier pre-updater build must install this version once; subsequent main-branch releases are discovered and downloaded automatically by the installed app.
- Interactive update/rollback tests WIN-026–WIN-031 and physical desktop acceptance WIN-001–WIN-031 remain external device checks. No physical Windows test result is claimed.


### Latest OTA release and installer lifecycle smoke test

- Windows Actions run #246 for commit `fcc219e89f51f9e42d586cb30c98b9b506a1e080` completed successfully.
  - Run: https://github.com/Srujan3208/aster-desktop/actions/runs/49968496770
  - Release build passed; **52/52 tests passed**; Inno installer compiled; Windows smoke test successfully installed Aster, performed a same-path in-place upgrade, verified the uninstall registry InstallLocation/version, and uninstalled it; the OTA release was published.
- Current OTA-enabled release at verification: `v0.1.0.246`.
  - Release: https://github.com/Srujan3208/aster-desktop/releases/tag/v0.1.0.246
  - Installer SHA-256: `397cf10857864809fc1ace249b99fcd57393ffeaae73ecb1e5c79f70e49249ee`.
  - Actions artifact ID `17075799634`, expires 31 December 2026.
- This smoke test validates the installer lifecycle on a hosted Windows runner. It does not replace the interactive microphone/screen/provider tests on the user's Windows machine.
