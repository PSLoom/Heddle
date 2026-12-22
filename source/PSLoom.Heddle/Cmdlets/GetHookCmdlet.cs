// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using JetBrains.Annotations;
using PSLoom.Heddle.Runtime;

namespace PSLoom.Heddle.Cmdlets;

/// <summary>Lists registered hooks in the order they run.</summary>
[Cmdlet(VerbsCommon.Get, "Hook")]
[OutputType(typeof(HookRegistration))]
[PublicAPI]
public sealed class GetHookCmdlet : PSCmdlet {
  /// <summary>Gets or sets the event to filter by.</summary>
  [Parameter(Position = 0)]
  public HookKind? Kind { get; set; }

  /// <summary>Gets or sets the name to filter by.</summary>
  [Parameter]
  public string? Name { get; set; }

  /// <inheritdoc />
  protected override void ProcessRecord()
    => WriteObject(
      HookRegistry
        .ForCurrent()
        .Get(Kind)
        .Where(registration
          => Name is null || string.Equals(registration.Name, Name, StringComparison.OrdinalIgnoreCase)),
      true);
}
