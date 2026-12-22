// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using PSLoom.Heddle.Runtime;

namespace PSLoom.Heddle.Wiring;

/// <summary>Connects one hook kind to the engine mechanism that raises it.</summary>
internal interface IHookWiring {
  /// <summary>Connects the mechanism, or repairs the connection when it was replaced.</summary>
  /// <param name="shell">The engine objects of the session.</param>
  /// <returns><see langword="false" /> when the mechanism is not available in this session.</returns>
  bool Connect(ShellContext shell);

  /// <summary>Restores the session to its state before <see cref="Connect" />.</summary>
  void Disconnect();
}
