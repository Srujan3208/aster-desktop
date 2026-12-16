# Stage 4 — Build

Build on Windows with the .NET SDK and .NET Framework 4.8.1 Developer Pack/reference assemblies:

```powershell
dotnet restore src/Aster.Desktop/Aster.Desktop.csproj
dotnet build src/Aster.Desktop/Aster.Desktop.csproj -c Release
```

Run with `dotnet run --project src/Aster.Desktop/Aster.Desktop.csproj`. Use `scripts/publish.ps1` to copy the build output into `artifacts/publish/windows`.