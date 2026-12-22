// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using PSLoom.Heddle.Events;
using PSLoom.Heddle.Runtime;

namespace PSLoom.Heddle.Wiring;

internal sealed class CommandNotFoundWiring(HookStore store) : IHookWiring {
  // The engine looks up "get-name" before "name", which would run every action twice.
  private const string IMPLICIT_PREFIX = "get-";
  private ShellContext? _shell;

  public bool Connect(ShellContext shell) {
    if (_shell is null) {
      _shell = shell;
      shell.Session.InvokeCommand.CommandNotFoundAction += OnCommandNotFound;
    }

    return true;
  }

  public void Disconnect() {
    if (_shell is not null) {
      _shell.Session.InvokeCommand.CommandNotFoundAction -= OnCommandNotFound;
      _shell = null;
    }
  }

  private void OnCommandNotFound(object? sender, CommandLookupEventArgs args) {
    if (_shell is null ||
        args.StopSearch ||
        args.CommandName.StartsWith(IMPLICIT_PREFIX, StringComparison.Ordinal)) {
      return;
    }

    var hookEvent = new CommandNotFoundEvent(args.CommandName);
    HookDispatcher.Dispatch(store, _shell.Host, hookEvent);

    if (hookEvent.Resolution is not null) {
      args.CommandScriptBlock = hookEvent.Resolution;
      args.StopSearch = true;
    }
  }
}
