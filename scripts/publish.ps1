param(
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"

$project = Join-Path $PSScriptRoot "..\src\Aster.Desktop\Aster.Desktop.csproj"
$project = [System.IO.Path]::GetFullPath($project)
$projectDir = Split-Path $project -Parent
$publishRoot = Join-Path $PSScriptRoot "..\artifacts\publish"
$publishOutput = Join-Path $publishRoot "windows-net481"
$packagePath = Join-Path $publishRoot "AsterDesktop-windows-net481.zip"
$checksumPath = "$packagePath.sha256"

if (-not (Test-Path $project -PathType Leaf)) {
    throw "Project file not found: $project"
}

# Remove only this script's generated output; source and user data are untouched.
if (Test-Path $publishOutput) {
    Remove-Item $publishOutput -Recurse -Force
}
if (Test-Path $packagePath) {
    Remove-Item $packagePath -Force
}
if (Test-Path $checksumPath) {
    Remove-Item $checksumPath -Force
}
New-Item -ItemType Directory -Force -Path $publishRoot | Out-Null

dotnet restore $project
if ($LASTEXITCODE -ne 0) {
    throw "dotnet restore failed with exit code $LASTEXITCODE"
}

dotnet publish $project --configuration $Configuration --no-restore --output $publishOutput
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish failed with exit code $LASTEXITCODE"
}

$application = Join-Path $publishOutput "Aster.Desktop.exe"
if (-not (Test-Path $application -PathType Leaf)) {
    throw "Published application executable was not found: $application"
}

$projectXml = [xml](Get-Content $project -Raw)
$version = [string]($projectXml.Project.PropertyGroup | ForEach-Object { $_.Version } | Where-Object { $_ } | Select-Object -First 1)
if ([string]::IsNullOrWhiteSpace($version)) {
    $version = "0.0.0"
}

$commit = $env:GITHUB_SHA
if ([string]::IsNullOrWhiteSpace($commit)) {
    $commit = (git -C (Join-Path $PSScriptRoot "..") rev-parse HEAD 2>$null)
    if ($LASTEXITCODE -ne 0) { $commit = "unknown" }
}

$manifest = [ordered]@{
    product = "Aster Desktop"
    version = $version
    target = "Windows / .NET Framework 4.8.1"
    configuration = $Configuration
    commit = $commit
    buildUtc = [DateTime]::UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
    packaging = "Framework-dependent publish folder; .NET Framework 4.8.1 must be installed"
    installer = $false
    codeSigned = $false
    automaticUpdates = $false
}
$manifestPath = Join-Path $publishOutput "build-info.json"
$manifest | ConvertTo-Json -Depth 4 | Set-Content -Path $manifestPath -Encoding UTF8

$exeHash = (Get-FileHash -Path $application -Algorithm SHA256).Hash.ToLowerInvariant()
"SHA256  Aster.Desktop.exe  $exeHash" | Set-Content -Path (Join-Path $publishOutput "SHA256SUMS.txt") -Encoding ASCII

Compress-Archive -Path (Join-Path $publishOutput "*") -DestinationPath $packagePath -CompressionLevel Optimal
$packageHash = (Get-FileHash -Path $packagePath -Algorithm SHA256).Hash.ToLowerInvariant()
"$packageHash  $(Split-Path $packagePath -Leaf)" | Set-Content -Path $checksumPath -Encoding ASCII

Write-Host "Published application: $application"
Write-Host "Package: $packagePath"
Write-Host "SHA-256: $packageHash"
