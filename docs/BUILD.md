# Stage 4 — Build implementation

## Implemented in the current build stage
- Added local Windows text-to-speech output through System.Speech.Synthesis.
- Added explicit Speak response and Stop speech controls; speech is initiated only by the user and remains local to Windows.
- Connected the latest assistant plan message to speech playback and clear the pending spoken response when starting a new session.
- Replaced clipboard-based text injection with Unicode keyboard input through the Windows SendInput API. This avoids overwriting the user's clipboard during automation.
- Added cancellation checks between Unicode characters and guaranteed key-up cleanup for a partially accepted Unicode input pair.
- Ensured a mouse button release is attempted in a finally block if cancellation occurs during a click.
- Kept the existing approval gate, action allowlist, one-shot capture disclosure, and global emergency-stop shortcut.

## Build and verification
- GitHub Actions Windows workflow is the authoritative build/test gate for this commit series.
- Latest code commit: `636e84fb95335372669860b3aa6d85322b5ebc0a`.
- CI status: pending at the time this document was written. See [Windows build workflow](../.github/workflows/windows-build.yml).
- Local Windows runtime checks have not been performed in this environment.

## Remaining build-stage limitations
- Speech recognition and synthesis use Windows System.Speech; available languages and voices depend on installed Windows speech components.
- This is turn-based voice input plus user-triggered spoken output, not yet continuous full-duplex voice conversation.
- Live screen streaming, on-screen annotation overlays, interruption/redirection during model planning, Windows UI Automation element targeting, persistent session history, and signed installer/update flow are not yet implemented.
- These are tracked as required capability gaps for subsequent backend, testing, and difference-analysis stages; they are not represented as shipped features.
