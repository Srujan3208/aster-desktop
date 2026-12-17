# Windows deployment and artifact verification

## Current package

The release workflow creates `artifacts/publish/AsterDesktop-windows-net481.zip` and an adjacent SHA-256 checksum. The ZIP contains the WPF application, `build-info.json` provenance metadata and `SHA256SUMS.txt`.

This is a framework-dependent preview package. Windows must have .NET Framework 4.8.1 installed. It is not an installer, signed executable, MSIX, auto-updater or stable public release.

## Reproduce on Windows

Requires the .NET SDK and .NET Framework 4.8.1 targeting pack.

```powershell
./scripts/publish.ps1 -Configuration Release
```

The script restores and publishes the application, verifies that `Aster.Desktop.exe` exists, records the version and commit, hashes the executable, creates the ZIP and hashes the ZIP. It only cleans its own generated publish output.

## CI artifact

The Windows workflow runs restore, Release build and tests. On pushes to `main` and manual workflow dispatches, it then packages the application and uploads the ZIP and checksum as a GitHub Actions artifact retained for 14 days. Pull requests do not publish artifacts.

For every candidate, verify a successful workflow for the exact commit, confirm the artifact exists, inspect the ZIP contents, validate the checksum, and complete physical Windows installation/launch tests using `docs/WINDOWS_MANUAL_TEST_PLAN.md`.

## Release restrictions

Do not distribute this as a stable release. The Stage 10 NO-GO remains until WIN-001–WIN-015, security/accessibility review, provider interoperability, signed installer, upgrade/uninstall, and authenticated update/rollback gates have evidence and approval.
