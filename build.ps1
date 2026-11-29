param(
    [ValidateSet('Debug', 'Release')][string]$Configuration = 'Release',
    [switch]$Publish,
    [string]$OutputDirectory
)
$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot
$localSdk = Join-Path $PSScriptRoot '.dotnet\dotnet.exe'
$sdk = if (Test-Path -LiteralPath $localSdk) { $localSdk } else { 'dotnet' }
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_CLI_HOME = Join-Path $PSScriptRoot '.cli'
$env:DOTNET_NOLOGO = '1'
& $sdk restore RobloxAfkManager.sln --configfile NuGet.Config
if ($LASTEXITCODE -ne 0) { throw 'Restore failed. Install the .NET 10 SDK for Windows x64.' }
& $sdk build RobloxAfkManager.sln -c $Configuration --no-restore
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
& $sdk "tests\RobloxAfkManager.Tests\bin\$Configuration\net10.0-windows\RobloxAfkManager.Tests.dll"
if ($LASTEXITCODE -ne 0) { throw 'Regression tests failed.' }
if ($Publish) {
    [xml]$appProject = Get-Content -LiteralPath 'src\RobloxAfkManager.App\RobloxAfkManager.App.csproj'
    $version = [string]$appProject.Project.PropertyGroup.Version
    $packageName = "RobloxAfkManager-v$version-win-x64"
    $destination = if (-not $OutputDirectory) { Join-Path $PSScriptRoot "artifacts\$packageName" }
        elseif ([System.IO.Path]::IsPathRooted($OutputDirectory)) { [System.IO.Path]::GetFullPath($OutputDirectory) }
        else { [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot $OutputDirectory)) }
    & $sdk publish src\RobloxAfkManager.App\RobloxAfkManager.App.csproj -c $Configuration --no-restore --self-contained false -o $destination -p:DebugType=None -p:DebugSymbols=false
    if ($LASTEXITCODE -ne 0) { throw 'Publish failed.' }
    # What a user gets: the app, a plain-text quick start, the license and the changelog. Developer docs stay on GitHub,
    # and the WebView2 package's IntelliSense files (*.xml) are not needed to run.
    Get-ChildItem -LiteralPath $destination -Filter '*.xml' -File | Remove-Item -Force
    $packagedDocs = Join-Path $destination 'docs'
    if (Test-Path -LiteralPath $packagedDocs) { Remove-Item -LiteralPath $packagedDocs -Recurse -Force }
    Remove-Item -LiteralPath (Join-Path $destination 'README.md') -Force -ErrorAction SilentlyContinue
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'package\Read me first.txt') -Destination $destination
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'LICENSE') -Destination (Join-Path $destination 'LICENSE.txt')
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'CHANGELOG.md') -Destination $destination
    $archive = "$destination.zip"
    if (Test-Path -LiteralPath $archive) { Remove-Item -LiteralPath $archive -Force }
    Compress-Archive -Path (Join-Path $destination '*') -DestinationPath $archive -Force
    Write-Output "Runnable application: $destination\RobloxAfkManager.exe"
    Write-Output "Archive: $archive"
}

