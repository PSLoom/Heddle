# Events

Every event has `Kind` and `Timestamp`. Actions run one at a time, in registration order, on the shell thread. An action that triggers its own event does not run again for it.

## DirectoryChanged

Fires after the location changes, through any command or provider. Changing to the current directory does not fire.

- `OldPath`, `NewPath`: `PathInfo` objects. Use `.Path` for text.

## PrePrompt

Fires before each prompt. Your `prompt` function still sees the `$?` and `$LASTEXITCODE` of the last command.

If another tool replaces `prompt` after you register, the module notices when the next line is read and connects again. The hook misses one prompt.

## PreExecute

Fires once for each accepted command line, before it runs. A multi-line command arrives whole. Blank lines and `Ctrl+C` do not fire.

- `CommandLine`: the accepted text. Changing it is not supported.

This event needs PSReadLine. Without it, `Register-Hook` shows a warning.

## CommandNotFound

Fires when PowerShell cannot find a command. `Get-Command` with an unknown name also fires it.

- `CommandName`: the missing name.
- `ResolveWith(ScriptBlock)`: runs the script block with the original arguments. The remaining actions are skipped.

PowerShell looks up `get-name` before `name`. The module ignores names that start with lowercase `get-`, so a mistyped `get-something` in lowercase does not fire.

## Idle

Fires about every 300 ms while the command line is empty. Output from an `Idle` action can disturb the prompt on screen. `Trace-Hook` lists only slow or failed `Idle` invocations.

## SessionExiting

Fires when the session ends normally, for example with `exit`. It does not fire when the process is killed.
