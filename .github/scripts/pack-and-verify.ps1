#!/usr/bin/env pwsh
#Requires -Version 7.6

<#
.SYNOPSIS
  Packs the module into artifacts/packages and checks what the package contains.
.DESCRIPTION
  The solution must be restored. Without an expected version, the one resolved from Git is used.
#>
[CmdletBinding()]
param([string] $ExpectedVersion)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true

$name = 'PSLoom.Heddle'
$root = Resolve-Path (Join-Path $PSScriptRoot '../..')
$module = Join-Path $root "artifacts/$name"
$packages = Join-Path $root 'artifacts/packages'

foreach ($directory in $module, $packages) {
  if (Test-Path -LiteralPath $directory) { Remove-Item -LiteralPath $directory -Recurse }
}

$null = New-Item -ItemType Directory -Path $packages
dotnet publish (Join-Path $root "source/$name/$name.csproj") -c Release --no-restore -o $module

$version = (Test-ModuleManifest -Path (Join-Path $module "$name.psd1")).Version.ToString()
if ($ExpectedVersion -and $version -ne $ExpectedVersion) {
  throw "The manifest is at version '$version', expected '$ExpectedVersion'."
}

Compress-PSResource -Path $module -DestinationPath $packages
$package = Join-Path $packages "$name.$version.nupkg"
if (-not (Test-Path -LiteralPath $package)) { throw "Expected package '$package' was not produced." }

$archive = [System.IO.Compression.ZipFile]::OpenRead($package)
try { $entries = $archive.Entries.FullName } finally { $archive.Dispose() }

$required = @(
  "$name.dll", "$name.psd1", "$name.Format.ps1xml", 'README.md', 'LICENSE.md',
  "en-US/$name.dll-Help.xml", 'en-US/about_PSLoom_Heddle.help.txt'
)
$missing = $required | Where-Object { $_ -notin $entries }
if ($missing) { throw "The package is missing: $($missing -join ', ')." }

# PowerShell provides its own assemblies. A second copy would break the module.
$unexpected = $entries | Where-Object { $_ -like '*.dll' -and $_ -ne "$name.dll" }
if ($unexpected) { throw "The package must not contain: $($unexpected -join ', ')." }

# A new process proves that the published files alone are enough.
$check = "Import-Module '$module' -ErrorAction Stop; (Get-Command -Module $name).Count"
$count = & (Join-Path $PSHOME ($IsWindows ? 'pwsh.exe' : 'pwsh')) -NoProfile -NonInteractive -Command $check
if ([int] $count -ne 4) { throw "The packed module exports $count cmdlets, expected 4." }

Write-Output "Packed $package"
