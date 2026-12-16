# Stage 6 — Testing

The xUnit project covers safe in-bounds clicks, out-of-bounds click rejection, sensitive text rejection, unknown action rejection, action-count limits, and unapproved keyboard shortcuts.

Run `dotnet test tests/Aster.Desktop.Tests/Aster.Desktop.Tests.csproj -c Release` on Windows. The source authoring environment did not have the Windows desktop toolchain, so no successful local build or runtime test is claimed. GitHub Actions is configured to run the Windows build and test suite.