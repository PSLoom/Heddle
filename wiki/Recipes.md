# Recipes

## Activate a Python environment when you enter a project

```powershell
Register-Hook DirectoryChanged -Name venv {
  $script = Join-Path $_.NewPath.Path '.venv' ($IsWindows ? 'Scripts' : 'bin') 'Activate.ps1'
  if (Test-Path -LiteralPath $script) { . $script }
}
```

## Report slow commands

```powershell
Register-Hook PreExecute -Name timer-start { $global:commandStarted = Get-Date }

Register-Hook PrePrompt -Name timer-stop {
  if ($global:commandStarted) {
    $elapsed = (Get-Date) - $global:commandStarted
    if ($elapsed.TotalSeconds -ge 5) { "Took $($elapsed.ToString('mm\:ss'))" }
    $global:commandStarted = $null
  }
}
```

## Correct typos

```powershell
$global:typos = @{ gti = 'git'; dokcer = 'docker' }

Register-Hook CommandNotFound -Name typos {
  $command = $global:typos[$_.CommandName]
  if ($command) { $_.ResolveWith({ & $command @args }.GetNewClosure()) }
}
```

## Load a module after the first prompt

```powershell
Register-Hook Idle -Name load-later {
  Unregister-Hook Idle load-later
  Import-Module posh-git -Global
}
```

## Save something on exit

```powershell
Register-Hook SessionExiting -Name last-directory {
  Set-Content -LiteralPath (Join-Path $HOME '.last-directory') -Value $PWD.Path
}
```
