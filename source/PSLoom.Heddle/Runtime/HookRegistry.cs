// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation.Runspaces;
using System.Runtime.CompilerServices;

namespace PSLoom.Heddle.Runtime;

/// <summary>Resolves the hook state that belongs to a runspace.</summary>
internal static class HookRegistry {
  private readonly static ConditionalWeakTable<Runspace, HookStore> _stores = [];

  public static HookStore For(Runspace runspace)
    => _stores.GetValue(runspace, static _ => new HookStore());

  public static HookStore ForCurrent()
    => For(Runspace.DefaultRunspace ?? throw new InvalidOperationException("There is no current runspace."));
}
