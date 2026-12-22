// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using JetBrains.Annotations;
using PSLoom.Heddle.Runtime;

namespace PSLoom.Heddle;

/// <summary>Restores the session when the module is removed.</summary>
[PublicAPI]
public sealed class ModuleLifecycle : IModuleAssemblyCleanup {
  /// <inheritdoc />
  public void OnRemove(PSModuleInfo psModuleInfo)
    => HookRegistry.ForCurrent().Wirings.DisconnectAll();
}
