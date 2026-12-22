// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using PSLoom.Heddle.Events;
using PSLoom.Heddle.Runtime;

namespace PSLoom.Heddle.Wiring;

internal sealed class DirectoryChangedWiring(HookStore store) : IHookWiring {
  private ShellContext? _shell;

  public bool Connect(ShellContext shell) {
    if (_shell is null) {
      _shell = shell;
      shell.Session.InvokeCommand.LocationChangedAction += OnLocationChanged;
    }

    return true;
  }

  public void Disconnect() {
    if (_shell is not null) {
      _shell.Session.InvokeCommand.LocationChangedAction -= OnLocationChanged;
      _shell = null;
    }
  }

  private void OnLocationChanged(object? sender, LocationChangedEventArgs args) {
    if (_shell is not null &&
        !string.Equals(args.OldPath.Path, args.NewPath.Path, StringComparison.Ordinal)) {
      HookDispatcher.Dispatch(store, _shell.Host, new DirectoryChangedEvent(args.OldPath, args.NewPath));
    }
  }
}
