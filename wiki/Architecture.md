# Architecture

```text
engine mechanism -> wiring -> event object -> HookDispatcher -> actions
```

| Unit | Responsibility |
|---|---|
| `HookRegistry` | Finds the state of a runspace. State never crosses runspaces. |
| `HookStore` | Registrations in order, wirings, trace, and running events. |
| `WiringSet`, `IHookWiring` | Connect each event to the engine and undo it. |
| `FunctionWrapper` | Replaces a global function and remembers the original. |
| `HookDispatcher` | Runs actions, isolates failures, blocks reentrancy, records the trace. |
| `HookBridge` | Public entry points for the installed functions. Not a supported API. |
| `ModuleLifecycle` | Disconnects everything on `Remove-Module`. |

## Contracts that are easy to break

- **Engine events use a script block, not a delegate.** The engine runs a delegate for `OnIdle` on a thread without a runspace.
- **Actions run through `ScriptBlock.Invoke`, not a `PowerShell` instance.** The engine refuses new pipelines while the session closes, which would break `SessionExiting`.
- **The prompt wrapper reads `$?` first and restores it last.** Every statement resets it.
- **The line reader wrapper calls the original first.** PSReadLine reads `$?` in its first statement.
- **A wrapper is recognized by its text.** It must never be saved as the original, or the prompt recurses forever.
- **`PipelineStoppedException` is rethrown.** Otherwise `Ctrl+C` cannot interrupt an action.

## Tests

- `tests/PSLoom.Heddle.Tests` runs the module in runspaces inside the test process.
- `tests/PSLoom.Heddle.EndToEnd.Tests` types into a real `pwsh` in a pseudoterminal. Behavior that depends on PSReadLine, idle events, or session exit is only proven there.
