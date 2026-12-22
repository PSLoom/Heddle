// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using PSLoom.Heddle.Events;
using PSLoom.Heddle.Runtime;

namespace PSLoom.Heddle.Wiring;

/// <summary>Owns the wirings of one runspace.</summary>
internal sealed class WiringSet(HookStore store) {
  private readonly CommandNotFoundWiring _commandNotFound = new(store);
  private readonly DirectoryChangedWiring _directoryChanged = new(store);

  public EngineEventWiring Idle { get; } = new(store, PSEngineEvent.OnIdle, "[PSLoom.Heddle.HookBridge]::OnIdle()",
    static () => new IdleEvent());

  public PromptWiring Prompt { get; } = new(store);

  public ReadLineWiring ReadLine { get; } = new(store);

  public EngineEventWiring SessionExiting { get; } = new(store, PSEngineEvent.Exiting,
    "[PSLoom.Heddle.HookBridge]::OnSessionExiting()", static () => new SessionExitingEvent());

  public bool Connect(HookKind kind, ShellContext shell) {
    if (kind is HookKind.PrePrompt) {
      // Reading a line is how a replaced prompt is noticed. PrePrompt still works without it.
      ReadLine.Connect(shell);
    }

    return For(kind).Connect(shell);
  }

  public void DisconnectAll() {
    foreach (var kind in Enum.GetValues<HookKind>()) For(kind).Disconnect();
  }

  private IHookWiring For(HookKind kind)
    => kind switch {
      HookKind.DirectoryChanged => _directoryChanged,
      HookKind.PrePrompt => Prompt,
      HookKind.PreExecute => ReadLine,
      HookKind.CommandNotFound => _commandNotFound,
      HookKind.Idle => Idle,
      HookKind.SessionExiting => SessionExiting,
      var _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown hook kind.")
    };
}
