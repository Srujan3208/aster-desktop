# Aster Desktop — Privacy and data-flow notice

**Status:** Preview disclosure, 2026-12-17. Describes the current repository implementation; it is not a legal compliance certification or a substitute for the configured provider's terms.

## Data processed
- **Task instruction:** text entered by the user or transcript from optional, user-started Windows speech recognition.
- **Screen image:** the initial still screenshot after the user chooses Capture & plan and accepts consent; if autonomous execution is approved, additional still screenshots are captured at verification checkpoints (up to 12 cycles or 15 minutes). Aster temporarily hides its own workspace while capturing the underlying desktop, then restores it. No continuous video stream is implemented.
- **Accessibility context:** bounded names and ephemeral element IDs for visible, enabled, non-sensitive foreground controls that expose InvokePattern. Password, edit and document subtrees are excluded; the collector does not read ValuePattern/TextPattern content. IDs exist only for the current observation and are not persisted.
- **Model response:** structured action-plan data returned by the configured endpoint.
- **Execution:** the initial action batch is shown for review and the user explicitly approves the task. Subsequent batches are generated from fresh still observations and locally revalidated before execution under the same task-level approval.
- **Local history:** bounded lifecycle/execution metadata; excludes prompts, screenshots, model responses, action text and credentials.

## Data transmission
The task instruction, still screenshot and bounded accessibility outline (including ephemeral IDs for eligible controls) are sent over HTTPS to the model endpoint configured by the user after explicit capture consent. When the user approves autonomous execution, Aster sends further still screenshots and task-continuation context at each verification checkpoint until the task completes, the user stops it, a safe continuation is unavailable, or the 12-cycle/15-minute limit is reached. A new spoken instruction during an active voice session interrupts the current batch and is sent with the next screen observation for replanning. HTTP is permitted only for loopback development endpoints. This MVP has no Aster-hosted backend, account service, database, telemetry service or credential relay.

The configured provider processes requests under its own terms, retention settings, regional processing and policies. Aster cannot control or guarantee provider-side retention, training use, access, deletion or location. Review the provider's current terms before sending screen content.

## Local storage
- Endpoint/model settings live under the current user's LocalAppData application folder.
- API key is protected with Windows DPAPI CurrentUser; it is not intended to be stored in plaintext in settings.json.
- Activity history is local and bounded to 200 metadata records.
- Screenshots and model responses are not intentionally persisted by the current history service.
- Protect the Windows account and device.

## Voice
Speech recognition is optional and user-started with Windows speech APIs. While an approved task is running, recognized speech is interpreted as a redirection instruction; exact stop/cancel/abort phrases cancel execution. Start Voice before running a task to enable hands-free redirection. Speech synthesis is local Windows text-to-speech and user-triggered. This is not continuous model-audio streaming or full-duplex voice conversation.

## User controls and safety
- Decline screen consent to prevent capture/provider transmission for that request.
- Review the initial action batch and approve the complete bounded autonomous task before it begins. Follow-up batches are automatically executed only after local policy validation.
- Stop execution with the Stop control, Ctrl+Alt+Pause, or a spoken stop command while Voice is active. A new spoken instruction redirects the task; physical keyboard/mouse input yields control to the user.
- Aster revalidates every action immediately before dispatch. It activates the observed target window before input so actions are not sent to Aster's own workspace. UI Automation invocation is limited to current, visible, enabled, non-sensitive controls that expose InvokePattern; stale or changed-window references fail closed. Screenshot coordinates are mapped to physical display coordinates, and a display-size change invalidates the mapping. Each action batch has a five-minute maximum. The whole autonomous task is limited to 12 batches or 15 minutes.
- Sensitive-intent filtering is heuristic defense-in-depth, not a guarantee that all sensitive or consequential actions can be recognized. Do not use the preview for credentials, payments, destructive actions or message submission.
- Physical keyboard/mouse input is monitored during approved execution to support takeover; low-level hooks may not cover secure desktops or every elevated session.
- Do not use the preview for passwords, OTPs, payments, financial transfers, sending messages, destructive operations or security changes. Do not submit secrets or sensitive information.

## Logs and diagnostics
Local history is metadata-only. Provider error response bodies are not echoed into gateway error messages. This does not promise that Windows, the configured provider, network infrastructure or third-party software creates no logs. Avoid sharing logs/screenshots containing private data or credentials.

## Deletion
Users may remove local settings/history by closing Aster and deleting `%LOCALAPPDATA%\\AsterDesktop` from their own Windows profile. This folder contains `settings.json` and `activity.json`; deleting it also removes the saved endpoint, model and encrypted API-key configuration. Back up anything needed first. Any provider-side copies must be managed directly with that provider.



## Automatic update traffic

Installed copies contact the public GitHub Releases API at startup and every six hours when no autonomous task is running. When a newer preview version is available, Aster downloads the installer and checksum from the same GitHub release over HTTPS. This request does not include task prompts, screenshots, model responses, API keys, voice transcripts or activity history. GitHub may receive standard network metadata, including IP address, user agent and requested release/asset URLs. The updater only operates for installations under Program Files; portable/developer builds do not check for updates.

## Contact and updates
Use project GitHub Issues for general support. For potential vulnerabilities, use the repository's private vulnerability reporting / Security Advisories feature when available. Do not post credentials or sensitive screen content publicly.

The updater verifies the installer against the SHA-256 checksum published alongside it. Because the installer is currently unsigned and the checksum is hosted by the same GitHub release, this detects corruption but does not independently authenticate the publisher if the repository is compromised. Review this notice against the exact release build and update it whenever data flows or retention behavior changes.
