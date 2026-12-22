# Troubleshooting

## A hook does not run

1. Check that it is registered: `Get-Hook`.
2. Check whether it ran or failed: `Trace-Hook -Last 20`.
3. Read the full error: `(Trace-Hook | Where-Object Exception)[-1].Exception | Format-List * -Force`.

The warning for a failing action appears only once per registration. `Trace-Hook` records every failure.

## PreExecute never fires

- "This session has no interactive line reader": import PSReadLine, then register the hook again.
- Another tool may have replaced `PSConsoleHostReadLine` after you registered. Register the hook again, or register it after that tool loads.

## A variable set in an action is empty outside it

Actions run in their own scope. Use `$global:name`.

## The prompt is slow

`Trace-Hook | Sort-Object Elapsed -Descending | Select-Object -First 5` shows the slowest actions. Actions over 200 ms are marked `Slow`.

## Remove-Module leaves a prompt function that mentions HookBridge

Another tool wrapped the module's prompt function. The module leaves it in place, because removing it would break that tool. It only calls your original prompt.
