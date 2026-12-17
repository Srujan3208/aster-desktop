# Aster Desktop — Windows computer-use assistant

Aster Desktop is an independent Windows desktop assistant built with original code and UI. It aims to make natural-language desktop assistance practical through voice/text input, screen understanding, visible action plans and user-supervised computer control.

**Your desktop. Your call.**

**This is not an official OpenAI product and is not affiliated with OpenAI.** It does not copy proprietary source, assets, branding or private APIs.

## Current implementation

- WPF desktop workspace for Windows 10 (1903+) and Windows 11.
- Typed requests and Windows speech recognition input.
- Local Windows text-to-speech output with cancellation.
- Consent-gated primary-screen still capture and preview at task start and verification checkpoints.
- Configurable OpenAI-compatible vision endpoint routed through a local model gateway.
- HTTPS-only remote provider transport, loopback-only HTTP development support, cancellation, 90-second timeout, and 2 MiB response limit.
- Provider errors expose status metadata only; response bodies are not echoed or logged.
- Per-user DPAPI encryption for the API key.
- Structured action-plan preview and explicit task-level approval before autonomous execution.
- Bounded observe → plan → act → verify loop: up to 12 action batches or 15 minutes per approved task.
- Fresh still-image and accessibility-context observation between batches; explicit model completion signal.
- Per-action policy revalidation against the current primary-display bounds before every input dispatch.
- Constrained UI Automation InvokePattern targeting for visible, enabled, named, non-sensitive controls, with coordinate fallback.
- Restricted click, Unicode text injection, keyboard shortcuts and wait actions using Windows SendInput.
- Voice redirection and spoken stop commands while a user-started voice session is active.
- Stop button, physical keyboard/mouse takeover and global emergency stop: `Ctrl + Alt + Pause`.
- Screen capture downsampling to at most 1920×1080 and an 8 MiB PNG payload ceiling, with screenshot-to-display coordinate mapping for high-DPI displays.
- Aster hides its workspace during capture and reactivates the observed target window before sending input, so it does not click or type into its own UI.
- Atomic settings-file replacement to avoid truncated configuration writes.
- Bounded local activity history that excludes prompts, screenshots, model responses, action text and credentials.
- Built-in OTA updater for installed copies: versioned GitHub Releases checks at startup and every six hours when no autonomous task is running; HTTPS installer download, SHA-256 verification, in-place elevated update and automatic app restart.

## Known capability gaps

The current implementation is an early Windows foundation, not feature parity with any other product. It now supports bounded multi-step task continuation and voice-driven redirection, but still uses separate still-image requests and ordinary request/response model calls. It does not yet provide continuous live audio/video streaming, full-duplex voice, streaming inference, reliable UI Automation element targeting across arbitrary/dynamic applications (the current InvokePattern adapter is deliberately narrow), screen overlay annotations/drawing, pause/resume, multi-monitor capture, provider-specific realtime transports, robust retry/recovery, signed MSIX packaging or end-to-end Windows runtime verification. Automatic GitHub Releases updates are implemented for installed copies; signing and physical acceptance remain release work.

## Download and install (Windows)

**[Download Aster Desktop from GitHub Releases](https://github.com/Srujan3208/aster-desktop/releases)**

1. Open the newest versioned prerelease on the Releases page.
2. Download **Aster-Setup.exe** and **Aster-Setup.exe.sha256**.
3. Double-click **Aster-Setup.exe** and follow the setup wizard.
4. Choose whether to create a desktop shortcut, finish setup, then launch **Aster Desktop** from the Start Menu or desktop shortcut.

**Existing installations:** builds released before OTA support cannot update themselves. Install the newest release once over the existing Aster Desktop installation. After that, future releases are detected and downloaded automatically.

The installer is built for Windows x64 and installs the app under **Program Files\Aster Desktop**. It creates a Start Menu shortcut and an uninstall entry. Windows may show a SmartScreen/unknown-publisher warning because this installer is currently unsigned. The installer checks for **.NET Framework 4.8.1** and provides a link if it is missing. Release assets remain available with their GitHub Release and are not subject to the 14-day Actions-artifact retention period.

## Requirements

- Windows 10 1903+ or Windows 11.
- .NET Framework 4.8.1 Developer Pack / .NET SDK capable of building `net481` projects.
- A vision-capable OpenAI-compatible API endpoint and your own API key.
- Optional Windows speech recognition language pack and installed speech voices.

## Run

```powershell
dotnet restore
dotnet run --project src/Aster.Desktop/Aster.Desktop.csproj
```

## Publish

Run on Windows with the .NET SDK and .NET Framework 4.8.1 targeting pack:

```powershell
./scripts/publish.ps1 -Configuration Release
```

The script creates a versioned installer, developer ZIP and SHA-256 checksums. CI publishes the installer assets as a versioned GitHub prerelease for the in-app updater. This is a framework-dependent preview package; .NET Framework 4.8.1 must be installed. The installer is currently unsigned. Installed copies check at startup and every six hours when no autonomous task is running, download updates in the background, ask before restarting, and run the in-place installer with Windows elevation. Users do not need to download a new EXE manually for subsequent releases. See [Windows deployment and OTA updates](docs/DEPLOYMENT.md).

## Privacy and safety

- No continuous background screen recording or video stream is implemented.
- The first screenshot is sent to your configured model endpoint only after choosing **Capture & plan** and accepting the consent prompt.
- If you approve autonomous execution, Aster captures and sends additional still screenshots at verification checkpoints for that same task, until completion, stop or the 12-cycle/15-minute limit.
- You approve the initial task and action batch once. Follow-up batches are locally revalidated and may run automatically within that approved task; the restricted action allowlist remains in force.
- Local activity history stores event metadata only; it does not persist prompts, screenshots, model responses or action text.
- Passwords, OTPs, payments, financial transfers, sending messages, destructive operations and security changes are intentionally excluded from automated execution.
- Stop with the Stop button, say “stop” while voice recognition is active, take over with the physical keyboard/mouse, or press `Ctrl + Alt + Pause`. A new spoken instruction interrupts the current batch and triggers a fresh plan from the latest screen.
- Provider-side data handling is subject to that provider's terms.

## Project methodology

See the [Aster brand system](docs/BRAND.md), [privacy and data-flow notice](docs/PRIVACY.md), [launch readiness plan](docs/LAUNCH.md), and [Windows deployment guide](docs/DEPLOYMENT.md). See [the 11-stage execution tracker](docs/REPLICA_SKILL_EXECUTION.md), [capability gap analysis](docs/CAPABILITY_GAP_ANALYSIS.md), [go-to-market strategy](docs/GO_TO_MARKET.md), [architecture](docs/ARCHITECTURE.md), [design](docs/DESIGN.md), [threat model](docs/THREAT_MODEL.md), [automated testing](docs/TESTING.md) and [Windows manual test plan](docs/WINDOWS_MANUAL_TEST_PLAN.md) and [performance benchmark protocol](docs/PERFORMANCE_BENCHMARK.md).

## License

MIT. See `LICENSE`.
