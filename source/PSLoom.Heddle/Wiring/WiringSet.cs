// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using PSLoom.Heddle.Runtime;

namespace PSLoom.Heddle.Wiring;

/// <summary>Owns the wirings of one runspace.</summary>
internal sealed class WiringSet(HookStore store) {
  private readonly DirectoryChangedWiring _directoryChanged = new(store);

  public bool Connect(HookKind kind, ShellContext shell)
    => For(kind)?.Connect(shell) ?? false;

  public void DisconnectAll() {
    foreach (var kind in Enum.GetValues<HookKind>()) For(kind)?.Disconnect();
  }

  private IHookWiring? For(HookKind kind)
    => kind switch {
      HookKind.DirectoryChanged => _directoryChanged,
      var _ => null
    };
}
