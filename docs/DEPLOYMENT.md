# Windows installation and deployment

## Install Aster Desktop

For a first installation, open the Aster Desktop GitHub Releases page at https://github.com/Srujan3208/aster-desktop/releases and download **Aster-Setup.exe** plus **Aster-Setup.exe.sha256** from the newest versioned prerelease. Double-click it, approve the Windows administrator prompt, choose whether to create a desktop shortcut, and finish setup. The installer places Aster Desktop under Program Files, creates a Start Menu shortcut, and offers to launch the app when setup completes. Uninstall it from Windows Settings > Apps > Installed apps.

The installer requires .NET Framework 4.8.1. It checks for that prerequisite and stops with Microsoft's official download link if it is missing. Install the prerequisite and rerun Aster-Setup.exe.

## CI artifact

The Windows workflow assigns a monotonically increasing four-part version (0.1.0.<run number>), restores and builds Release, runs automated tests, compiles the Inno Setup installer, runs a Windows install → same-path upgrade → uninstall smoke test, and publishes a versioned GitHub prerelease on pushes to main and manual dispatches. Each release contains Aster-Setup.exe, its SHA-256 checksum, and the developer ZIP/checksum. Pull requests run build/tests but do not publish releases. Actions artifacts are retained for 14 days; GitHub Release assets remain attached to their release.

Verify the SHA-256 checksum before running the first installer. The installer is currently unsigned, so Windows SmartScreen/UAC may display an unknown-publisher warning. SHA-256 detects corruption or an asset mismatch; it is not a substitute for Authenticode publisher identity. Do not bypass warnings unless you have verified the GitHub repository and checksum.

## Reproduce on Windows

Requires the .NET SDK, .NET Framework 4.8.1 targeting pack, and Inno Setup 6.

\`\`\`powershell
choco install innosetup --yes
./scripts/publish.ps1 -Configuration Release
\`\`\`

**One-time bootstrap for existing users:** an older Aster executable cannot contain code that was not shipped with it. Install the current OTA-enabled release once over the existing installation. Subsequent versions are discovered and downloaded by the app itself; users do not repeat the manual installer download.

## Over-the-air updates

Installed copies of Aster Desktop automatically check the repository's GitHub Releases API at startup and every six hours when no autonomous task is running. The updater selects the highest versioned prerelease tag, downloads Aster-Setup.exe and its SHA-256 asset over HTTPS, enforces a 100 MiB download ceiling, streams the download to a temporary file, and verifies SHA-256 before making the installer available.

The user is prompted before installation. Choosing Install starts the verified Inno Setup installer with Windows elevation and in-place upgrade flags. The existing installation directory and AppId are preserved; Inno Setup closes the running app, replaces application files, and asks Windows Restart Manager to restart it. Declining leaves the current version running; the app remembers the deferred version for the current session. Network failures do not block normal app startup.

Updates are published automatically for every successful push to main and manual workflow dispatch. Pull requests do not publish releases. Release tags use v0.1.0.<GitHub Actions run number> and are marked prerelease while Aster remains in preview.

The updater only runs when the app executable is located under %ProgramFiles%\\Aster Desktop; developer builds and portable runs are not self-updated. It does not transmit prompts, screenshots, model output, API keys or activity history to GitHub. GitHub receives ordinary HTTPS request metadata such as IP address, user agent and requested release/asset URLs.

Trust boundary: the current installer is unsigned. The checksum is fetched from the same GitHub release as the installer and protects against accidental corruption, but it does not independently authenticate the publisher if the repository/release account is compromised. Authenticode signing requires a trusted code-signing certificate that is not currently configured. The updater does not yet implement delta updates or automatic rollback.

## Release restrictions

This is an installable preview, not a signed stable release. Complete physical Windows acceptance WIN-001–WIN-031, security/accessibility review, provider interoperability, code signing, rollback and release approval before public stable distribution. The installer does not claim to solve those release gates.
