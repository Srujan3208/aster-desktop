# Windows installation and deployment

## Install Aster Desktop

Download **Aster-Setup.exe** from the Artifacts section of a successful Windows build in GitHub Actions. Double-click it, approve the Windows administrator prompt, choose whether to create a desktop shortcut, and finish setup. The installer places Aster Desktop under Program Files, creates a Start Menu shortcut, and offers to launch the app when setup completes. Uninstall it from Windows Settings > Apps > Installed apps.

The installer requires .NET Framework 4.8.1. It checks for that prerequisite and stops with Microsoft's official download link if it is missing. Install the prerequisite and rerun Aster-Setup.exe.

## CI artifact

The Windows workflow runs restore, Release build and safety tests. On pushes to main and manual dispatches, it installs Inno Setup, publishes the application, compiles Aster-Setup.exe, and uploads the installer, checksum, and developer ZIP archive. Pull requests do not publish distributables. Artifacts are retained for 14 days.

Verify the SHA-256 checksum before running the installer. The installer is currently unsigned and does not include automatic updates. Windows SmartScreen may display an unknown-publisher warning. Do not bypass warnings unless you have verified the artifact source and checksum.

## Reproduce on Windows

Requires the .NET SDK, .NET Framework 4.8.1 targeting pack, and Inno Setup 6.

\`\`\`powershell
choco install innosetup --yes
./scripts/publish.ps1 -Configuration Release
\`\`\`

## Release restrictions

This is an installable preview, not a signed stable release. Complete physical Windows acceptance WIN-001–WIN-015, security/accessibility review, provider interoperability, code signing, update/rollback and release approval before public stable distribution. The installer does not claim to solve those release gates.
