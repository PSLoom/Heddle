# PSLoom.Heddle

Lifecycle hooks for PowerShell, in the style of zsh. Run your own script blocks when the directory changes, before the prompt, before a command, when a command is not found, while the shell is idle, and when the session exits.

```powershell
Register-Hook DirectoryChanged -Name announce { "$($_.OldPath) -> $($_.NewPath)" }

Register-Hook PreExecute -Name title { $Host.UI.RawUI.WindowTitle = $_.CommandLine }

Register-Hook CommandNotFound -Name typos {
  if ($_.CommandName -eq 'gti') { $_.ResolveWith({ git @args }) }
}
```

## Requirements

PowerShell 7.6 or later, on Windows, Linux, or macOS. The standard PSReadLine that ships with PowerShell is enough.

## Install

```powershell
Install-PSResource PSLoom.Heddle
```

Then add your hooks to `$PROFILE`:

```powershell
Import-Module PSLoom.Heddle
Register-Hook PrePrompt -Name example { }
```

To use changes that are not released yet, build the module with the .NET 10 SDK and import the folder:

```powershell
git clone https://github.com/psloom/heddle
dotnet publish heddle/source/PSLoom.Heddle/PSLoom.Heddle.csproj -c Release -o heddle/artifacts/PSLoom.Heddle
Import-Module ./heddle/artifacts/PSLoom.Heddle
```

## Events

| Event | zsh | Data |
|---|---|---|
| `DirectoryChanged` | `chpwd` | `OldPath`, `NewPath` |
| `PrePrompt` | `precmd` | |
| `PreExecute` | `preexec` | `CommandLine` |
| `CommandNotFound` | `command_not_found_handler` | `CommandName`, `ResolveWith(ScriptBlock)` |
| `Idle` | | |
| `SessionExiting` | `zshexit` | |

The action receives the event as `$_` and as its first argument. [Events](wiki/Events.md) describes when each one fires and its limits.

## Cmdlets

| Cmdlet | Purpose |
|---|---|
| `Register-Hook` | Add an action, or replace the one with the same event and name |
| `Get-Hook` | List actions in the order they run |
| `Unregister-Hook` | Remove an action |
| `Trace-Hook` | Show recent invocations, durations, and errors |

`Get-Help Register-Hook -Full` and `Get-Help about_PSLoom_Heddle` work offline.

## Good to know

- Importing the module changes nothing. The first action of an event connects it, and `Remove-Module` undoes it.
- The shell waits for actions. Keep `PrePrompt` and `Idle` actions fast.
- Name the actions in your profile, so that reloading it does not add them twice.
- A failing action shows one warning and never breaks the prompt.

## Documentation

- [Events](wiki/Events.md)
- [Recipes](wiki/Recipes.md)
- [Troubleshooting](wiki/Troubleshooting.md)
- [Architecture](wiki/Architecture.md) and [Contributing](CONTRIBUTING.md), for contributors

## License

[zlib/libpng](LICENSE.md)
