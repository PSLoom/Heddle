// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using JetBrains.Annotations;
using PSLoom.Heddle.Runtime;

namespace PSLoom.Heddle.Cmdlets;

/// <summary>Removes a registered hook.</summary>
[Cmdlet(VerbsLifecycle.Unregister, "Hook", DefaultParameterSetName = BY_ID)]
[PublicAPI]
public sealed class UnregisterHookCmdlet : PSCmdlet {
  private const string BY_ID = "ById";
  private const string BY_NAME = "ByName";

  /// <summary>Gets or sets the identifier of the registration to remove.</summary>
  [Parameter(Mandatory = true, ParameterSetName = BY_ID, ValueFromPipelineByPropertyName = true)]
  public Guid Id { get; set; }

  /// <summary>Gets or sets the event the registration reacts to.</summary>
  [Parameter(Mandatory = true, Position = 0, ParameterSetName = BY_NAME)]
  public HookKind Kind { get; set; }

  /// <summary>Gets or sets the name of the registration to remove.</summary>
  [Parameter(Mandatory = true, Position = 1, ParameterSetName = BY_NAME)]
  public string Name { get; set; } = null!;

  /// <inheritdoc />
  protected override void ProcessRecord() {
    var store = HookRegistry.ForCurrent();
    var byId = string.Equals(ParameterSetName, BY_ID, StringComparison.Ordinal);

    if (byId ? store.Remove(Id) : store.Remove(Kind, Name)) {
      return;
    }

    var message = byId ? $"No hook with Id '{Id}' is registered." : $"No {Kind} hook named '{Name}' is registered.";
    WriteError(
      new HookException(message, "HookNotFound", ErrorCategory.ObjectNotFound, byId ? Id : Name).ToErrorRecord());
  }
}
