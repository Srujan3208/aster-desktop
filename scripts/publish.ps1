param([string]$Configuration = "Release", [string]$Version = "")
$ErrorActionPreference = "Stop"
$project = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot "..\src\Aster.Desktop\Aster.Desktop.csproj"))
$publishRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot "..\artifacts\publish"))
$publishOutput = Join-Path $publishRoot "windows-net481"
$packagePath = Join-Path $publishRoot "AsterDesktop-windows-net481.zip"
$installerPath = Join-Path $publishRoot "Aster-Setup.exe"
if (-not (Test-Path $project -PathType Leaf)) { throw "Project file not found: $project" }
if (Test-Path $publishOutput) { Remove-Item $publishOutput -Recurse -Force }
foreach ($path in @($packagePath, "$packagePath.sha256", $installerPath, "$installerPath.sha256")) {
    if (Test-Path $path) { Remove-Item $path -Force }
}
New-Item -ItemType Directory -Force -Path $publishRoot | Out-Null
dotnet restore $project
if ($LASTEXITCODE -ne 0) { throw "dotnet restore failed with exit code $LASTEXITCODE" }
dotnet publish $project --configuration $Configuration --no-restore --output $publishOutput
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed with exit code $LASTEXITCODE" }
$application = Join-Path $publishOutput "Aster.Desktop.exe"
if (-not (Test-Path $application -PathType Leaf)) { throw "Published application executable was not found: $application" }
$projectXml = [xml](Get-Content $project -Raw)
$version = [string]($projectXml.Project.PropertyGroup | ForEach-Object { $_.Version } | Where-Object { $_ } | Select-Object -First 1)
if (-not [string]::IsNullOrWhiteSpace($Version)) { $version = $Version }
if ([string]::IsNullOrWhiteSpace($version)) { $version = "0.0.0.0" }
if ($version -notmatch '^\d+\.\d+\.\d+\.\d+
$commit = $env:GITHUB_SHA
if ([string]::IsNullOrWhiteSpace($commit)) {
    $commit = git -C (Join-Path $PSScriptRoot "..") rev-parse HEAD 2>$null
    if ($LASTEXITCODE -ne 0) { $commit = "unknown" }
}
$manifest = [ordered]@{
    product = "Aster Desktop"
    version = $version
    target = "Windows / .NET Framework 4.8.1"
    configuration = $Configuration
    commit = $commit
    buildUtc = [DateTime]::UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
    packaging = "Windows installer EXE; installs app files and shortcuts; requires .NET Framework 4.8.1"
    installer = $true
    codeSigned = $false
    automaticUpdates = $true
    updateChannel = "GitHub Releases prerelease"
}
$manifest | ConvertTo-Json -Depth 4 | Set-Content -Path (Join-Path $publishOutput "build-info.json") -Encoding UTF8
$exeHash = (Get-FileHash -Path $application -Algorithm SHA256).Hash.ToLowerInvariant()
"SHA256  Aster.Desktop.exe  $exeHash" | Set-Content -Path (Join-Path $publishOutput "SHA256SUMS.txt") -Encoding ASCII
Compress-Archive -Path (Join-Path $publishOutput "*") -DestinationPath $packagePath -CompressionLevel Optimal
$zipHash = (Get-FileHash -Path $packagePath -Algorithm SHA256).Hash.ToLowerInvariant()
"$zipHash  AsterDesktop-windows-net481.zip" | Set-Content -Path "$packagePath.sha256" -Encoding ASCII
$iscc = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
if (-not (Test-Path $iscc -PathType Leaf)) { throw "Inno Setup 6 compiler not found at $iscc" }
$installerDefinition = Join-Path $PSScriptRoot "installer.iss"
& $iscc "/DMyAppVersion=$version" $installerDefinition
if ($LASTEXITCODE -ne 0) { throw "Inno Setup compilation failed with exit code $LASTEXITCODE" }
if (-not (Test-Path $installerPath -PathType Leaf)) { throw "Installer EXE was not produced: $installerPath" }
$installerHash = (Get-FileHash -Path $installerPath -Algorithm SHA256).Hash.ToLowerInvariant()
"$installerHash  Aster-Setup.exe" | Set-Content -Path "$installerPath.sha256" -Encoding ASCII
Write-Host "Windows installer: $installerPath"
Write-Host "Installer SHA-256: $installerHash"
Write-Host "Developer archive: $packagePath"
) { throw "Version must contain four numeric components: $version" }
dotnet publish $project --configuration $Configuration --no-restore --output $publishOutput -p:Version=$version -p:AssemblyVersion=$version -p:FileVersion=$version -p:InformationalVersion="$version+$commit"
if ($LASTEXITCODE -ne 0) { throw "Versioned dotnet publish failed with exit code $LASTEXITCODE" }
$commit = $env:GITHUB_SHA
if ([string]::IsNullOrWhiteSpace($commit)) {
    $commit = git -C (Join-Path $PSScriptRoot "..") rev-parse HEAD 2>$null
    if ($LASTEXITCODE -ne 0) { $commit = "unknown" }
}
$manifest = [ordered]@{
    product = "Aster Desktop"
    version = $version
    target = "Windows / .NET Framework 4.8.1"
    configuration = $Configuration
    commit = $commit
    buildUtc = [DateTime]::UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
    packaging = "Windows installer EXE; installs app files and shortcuts; requires .NET Framework 4.8.1"
    installer = $true
    codeSigned = $false
    automaticUpdates = $false
}
$manifest | ConvertTo-Json -Depth 4 | Set-Content -Path (Join-Path $publishOutput "build-info.json") -Encoding UTF8
$exeHash = (Get-FileHash -Path $application -Algorithm SHA256).Hash.ToLowerInvariant()
"SHA256  Aster.Desktop.exe  $exeHash" | Set-Content -Path (Join-Path $publishOutput "SHA256SUMS.txt") -Encoding ASCII
Compress-Archive -Path (Join-Path $publishOutput "*") -DestinationPath $packagePath -CompressionLevel Optimal
$zipHash = (Get-FileHash -Path $packagePath -Algorithm SHA256).Hash.ToLowerInvariant()
"$zipHash  AsterDesktop-windows-net481.zip" | Set-Content -Path "$packagePath.sha256" -Encoding ASCII
$iscc = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
if (-not (Test-Path $iscc -PathType Leaf)) { throw "Inno Setup 6 compiler not found at $iscc" }
$installerDefinition = Join-Path $PSScriptRoot "installer.iss"
& $iscc "/DMyAppVersion=$version" $installerDefinition
if ($LASTEXITCODE -ne 0) { throw "Inno Setup compilation failed with exit code $LASTEXITCODE" }
if (-not (Test-Path $installerPath -PathType Leaf)) { throw "Installer EXE was not produced: $installerPath" }
$installerHash = (Get-FileHash -Path $installerPath -Algorithm SHA256).Hash.ToLowerInvariant()
"$installerHash  Aster-Setup.exe" | Set-Content -Path "$installerPath.sha256" -Encoding ASCII
Write-Host "Windows installer: $installerPath"
Write-Host "Installer SHA-256: $installerHash"
Write-Host "Developer archive: $packagePath"
