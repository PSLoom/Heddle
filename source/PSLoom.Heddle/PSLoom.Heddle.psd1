@{
  RootModule = 'PSLoom.Heddle.dll'
  ModuleVersion = '0.0.0' # Replaced with the version from Git during the build.
  GUID = 'a3f0c1de-6a52-4c0e-9d0b-6c3f8f3b7e21'
  Author = 'Bruno Sales'
  CompanyName = 'baliestri.dev'
  Copyright = '(c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.'
  Description = 'zsh-style lifecycle hooks for PowerShell'
  PowerShellVersion = '7.6'
  CompatiblePSEditions = @('Core')
  CmdletsToExport = @('Get-Hook', 'Register-Hook', 'Trace-Hook', 'Unregister-Hook')
  FunctionsToExport = @()
  AliasesToExport = @()
  VariablesToExport = @()
  FormatsToProcess = @('PSLoom.Heddle.Format.ps1xml')
  PrivateData = @{
    PSData = @{
      Tags = @('hooks', 'prompt', 'shell', 'zsh', 'psloom')
      ProjectUri = 'https://github.com/psloom/heddle'
      ReleaseNotes = 'https://github.com/psloom/heddle/releases'
      LicenseUri = 'https://github.com/psloom/heddle/blob/main/LICENSE.md'
    }
  }
}
