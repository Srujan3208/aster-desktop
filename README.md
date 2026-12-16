# Aster Desktop — Windows computer-use assistant

An independent Windows desktop assistant inspired by the interaction model described in OpenAI Skydive. It accepts typed or spoken instructions, captures a screen snapshot only when requested, asks a vision-capable model to propose a structured action plan, and requires explicit approval before computer control.

**This is not an official OpenAI product and is not affiliated with OpenAI.** It uses original code, project identity and UI assets.

## MVP capabilities
- WPF desktop workspace for Windows 10 (1903+) and Windows 11.
- Typed requests and optional Windows speech recognition.
- Explicit, one-shot primary-screen capture.
- Configurable OpenAI-compatible vision endpoint.
- Per-user DPAPI encryption for the API key.
- Structured plan preview and confirmation before execution.
- Restricted click, text paste, keyboard and wait actions.
- Global emergency stop: `Ctrl + Alt + Pause`.

## Limitations
This first build is not feature parity with Skydive. It uses discrete screenshots rather than continuous low-latency video/audio streaming. It does not yet provide robust UI Automation element targeting, overlay annotations, task redirection mid-run, or a signed installer. The configured model must support image input and return the JSON contract in `docs/ARCHITECTURE.md`.

## Requirements
- Windows 10 1903+ or Windows 11.
- .NET Framework 4.8.1 Developer Pack / .NET SDK capable of building `net481` projects.
- Optional vision-capable OpenAI-compatible API endpoint and your own API key.
- Optional Windows speech recognition language pack.

## Run
```powershell
dotnet restore
dotnet run --project src/Aster.Desktop/Aster.Desktop.csproj
```

## Publish
```powershell
./scripts/publish.ps1 -Runtime win-x64
```

Output: `artifacts/publish/win-x64/`. This is a self-contained folder publish, not a signed MSIX installer.

## Privacy and safety
- No background screen recording.
- A screenshot is captured and sent to your configured model endpoint only after clicking **Capture & plan**.
- Every plan requires explicit review and approval.
- Passwords, OTPs, payments, financial transfers, sending messages, destructive operations and security changes are intentionally excluded from automated execution.
- Stop with the Stop button or `Ctrl + Alt + Pause`.
- Do not capture screens containing private or sensitive data.
- Provider-side data handling is subject to that provider's terms.

## License
MIT. See `LICENSE`.
