# Stage 11 — Deployment

The repository includes a GitHub Actions workflow for Windows build and tests on pushes and pull requests to `main`. A local publish script copies the .NET Framework 4.8.1 build output into an artifacts folder.

The current deployment is source plus CI configuration only. There is no signed MSIX, winget package, auto-updater, hosted service, or public binary release yet.