# Aster Desktop — Windows computer-use assistant

Aster Desktop is an independent Windows desktop assistant built with original code and UI. It aims to make natural-language desktop assistance practical through voice/text input, screen understanding, visible action plans and user-supervised computer control.

**Your desktop. Your call.**

**This is not an official OpenAI product and is not affiliated with OpenAI.** It does not copy proprietary source, assets, branding or private APIs.

## Current implementation

- WPF desktop workspace for Windows 10 (1903+) and Windows 11.
- Typed requests and Windows speech recognition input.
- Local Windows text-to-speech output with cancellation.
- Explicit, one-shot primary-screen capture and preview.
- Configurable OpenAI-compatible vision endpoint routed through a local model gateway.
- HTTPS-only remote provider transport, loopback-only HTTP development support, cancellation, 90-second timeout, and 2 MiB response limit.
- Provider errors expose status metadata only; response bodies are not echoed or logged.
- Per-user DPAPI encryption for the API key.
- Structured action-plan preview and explicit approval before execution.
- Restricted click, Unicode text injection, keyboard shortcuts and wait actions.
- Stop button and global emergency stop: `Ctrl + Alt + Pause`.
- Bounded local activity history that excludes prompts, screenshots, model responses, action text and credentials.

## Known capability gaps

The current implementation is an early Windows foundation, not feature parity with any other product. It does not yet provide continuous live audio/video streaming, low-latency streaming inference, robust UI Automation element targeting, screen overlay annotations/drawing, interruption-driven mid-task replanning, multi-monitor capture, streaming provider transports and multi-provider adapters, signed MSIX packaging, automatic updates or end-to-end Windows runtime verification. These are tracked as required product work, not represented as completed features.

## Download and install (Windows)

**[Download the latest Aster Desktop Windows installer](https://github.com/Srujan3208/aster-desktop/actions/runs/49961943758)**

1. Open the workflow run linked above and scroll to **Artifacts**.
2. Download **AsterDesktop-Windows-Installer** and extract the downloaded ZIP.
3. Double-click **Aster-Setup.exe** and follow the setup wizard.
4. Choose whether to create a desktop shortcut, finish setup, then launch **Aster Desktop** from the Start Menu or desktop shortcut.

The installer is built for Windows x64 and installs the app under **Program Files\Aster Desktop**. It creates a Start Menu shortcut and an uninstall entry. Windows may show a SmartScreen/unknown-publisher warning because this installer is currently unsigned. The installer checks for **.NET Framework 4.8.1** and provides a link if it is missing. The GitHub Actions artifact is retained until **31 December 2026**; download it before it expires.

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

The script creates `artifacts/publish/AsterDesktop-windows-net481.zip` and a SHA-256 checksum. This is a framework-dependent preview package; .NET Framework 4.8.1 must be installed. It is not a signed installer, MSIX package or auto-updater. See [Windows deployment and artifact verification](docs/DEPLOYMENT.md).

## Privacy and safety

- No background screen recording; capture occurs only when requested.
- A screenshot is sent to your configured model endpoint only after choosing **Capture & plan**.
- Every plan requires explicit review and approval.
- Local activity history stores event metadata only; it does not persist prompts, screenshots, model responses or action text.
- Passwords, OTPs, payments, financial transfers, sending messages, destructive operations and security changes are intentionally excluded from automated execution.
- Stop with the Stop button or `Ctrl + Alt + Pause`.
- Provider-side data handling is subject to that provider's terms.

## Project methodology

See the [Aster brand system](docs/BRAND.md), [privacy and data-flow notice](docs/PRIVACY.md), [launch readiness plan](docs/LAUNCH.md), and [Windows deployment guide](docs/DEPLOYMENT.md). See [the 11-stage execution tracker](docs/REPLICA_SKILL_EXECUTION.md), [capability gap analysis](docs/CAPABILITY_GAP_ANALYSIS.md), [go-to-market strategy](docs/GO_TO_MARKET.md), [architecture](docs/ARCHITECTURE.md), [design](docs/DESIGN.md), [threat model](docs/THREAT_MODEL.md), [automated testing](docs/TESTING.md) and [Windows manual test plan](docs/WINDOWS_MANUAL_TEST_PLAN.md).

## License

MIT. See `LICENSE`.
