param([string]$Configuration = "Release")
$ErrorActionPreference = "Stop"
$project = Join-Path $PSScriptRoot "..\src\Aster.Desktop\Aster.Desktop.csproj"
$projectDir = Split-Path $project -Parent
$output = Join-Path $PSScriptRoot "..\artifacts\publish\windows"
dotnet restore $project
dotnet build $project -c $Configuration --no-restore
$buildOutput = Join-Path $projectDir "bin\$Configuration\net481"
New-Item -ItemType Directory -Force -Path $output | Out-Null
Copy-Item (Join-Path $buildOutput "*") $output -Recurse -Force
Write-Host "Copied Aster Desktop build to $output"
