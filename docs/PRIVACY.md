# Aster Desktop — Privacy and data-flow notice

**Status:** Preview disclosure, 2026-12-17. Describes the current repository implementation; it is not a legal compliance certification or a substitute for the configured provider's terms.

## Data processed
- **Task instruction:** text entered by the user or transcript from optional, user-started Windows speech recognition.
- **Screen image:** one still screenshot of the primary display when the user chooses Capture & plan and accepts the consent prompt.
- **Accessibility context:** bounded, read-only names of foreground UI elements. Password, edit and document subtrees are excluded; the current collector does not read ValuePattern/TextPattern content.
- **Model response:** structured action-plan data returned by the configured endpoint.
- **Execution:** supported, validated actions shown for review and explicitly approved.
- **Local history:** bounded lifecycle/execution metadata; excludes prompts, screenshots, model responses, action text and credentials.

## Data transmission
The instruction, screenshot and bounded accessibility outline are sent over HTTPS to the model endpoint configured by the user after explicit capture consent. HTTP is permitted only for loopback development endpoints. This MVP has no Aster-hosted backend, account service, database, telemetry service or credential relay.

The configured provider processes requests under its own terms, retention settings, regional processing and policies. Aster cannot control or guarantee provider-side retention, training use, access, deletion or location. Review the provider's current terms before sending screen content.

## Local storage
- Endpoint/model settings live under the current user's LocalAppData application folder.
- API key is protected with Windows DPAPI CurrentUser; it is not intended to be stored in plaintext in settings.json.
- Activity history is local and bounded to 200 metadata records.
- Screenshots and model responses are not intentionally persisted by the current history service.
- Protect the Windows account and device.

## Voice
Speech recognition is optional and user-started with Windows speech APIs. Speech synthesis is local Windows text-to-speech and user-triggered. The implementation is not continuous microphone monitoring or full-duplex streaming voice.

## User controls and safety
- Decline screen consent to prevent capture/provider transmission for that request.
- Inspect every proposed plan; decline unclear or inappropriate steps.
- Stop execution with the Stop control or Ctrl+Alt+Pause.
- Physical keyboard/mouse input is monitored during approved execution to support takeover; low-level hooks may not cover secure desktops or every elevated session.
- Do not use the preview for passwords, OTPs, payments, financial transfers, sending messages, destructive operations or security changes. Do not submit secrets or sensitive information.

## Logs and diagnostics
Local history is metadata-only. Provider error response bodies are not echoed into gateway error messages. This does not promise that Windows, the configured provider, network infrastructure or third-party software creates no logs. Avoid sharing logs/screenshots containing private data or credentials.

## Deletion
Users may remove local settings/history by closing Aster and deleting `%LOCALAPPDATA%\\AsterDesktop` from their own Windows profile. This folder contains `settings.json` and `activity.json`; deleting it also removes the saved endpoint, model and encrypted API-key configuration. Back up anything needed first. Any provider-side copies must be managed directly with that provider.

## Contact and updates
Use project GitHub Issues for general support. For potential vulnerabilities, use the repository's private vulnerability reporting / Security Advisories feature when available. Do not post credentials or sensitive screen content publicly.

Review this notice against the exact release build and update it whenever data flows or retention behavior changes.
