// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using PSLoom.Heddle.Events;
using PSLoom.Heddle.Runtime;

namespace PSLoom.Heddle.Wiring;

/// <summary>
///   Subscribes to an engine event through a script block, which the engine runs on the pipeline thread. A delegate
///   would not.
/// </summary>
internal sealed class EngineEventWiring(
  HookStore store,
  string engineEvent,
  string handler,
  Func<HookEvent> createEvent) : IHookWiring {
  private ShellContext? _shell;
  private PSEventSubscriber? _subscriber;

  public bool Connect(ShellContext shell) {
    if (_shell is null) {
      _shell = shell;
      _subscriber =
        shell.Runspace.Events.SubscribeEvent(null, null, engineEvent, null, ScriptBlock.Create(handler), true, false);
    }

    return true;
  }

  public void Disconnect() {
    if (_shell is not null) {
      _shell.Runspace.Events.UnsubscribeEvent(_subscriber);
      _shell = null;
      _subscriber = null;
    }
  }

  public void OnEngineEvent() {
    if (_shell is not null) {
      HookDispatcher.Dispatch(store, _shell.Host, createEvent());
    }
  }
}
