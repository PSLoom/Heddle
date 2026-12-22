// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using System.Management.Automation.Runspaces;
using JetBrains.Annotations;
using PSLoom.Heddle.Runtime;

namespace PSLoom.Heddle.Cmdlets;

/// <summary>Registers an action that runs when a shell event fires.</summary>
[Cmdlet(VerbsLifecycle.Register, "Hook")]
[OutputType(typeof(HookRegistration))]
[PublicAPI]
public sealed class RegisterHookCmdlet : PSCmdlet {
  /// <summary>Gets or sets the event to react to.</summary>
  [Parameter(Mandatory = true, Position = 0)]
  public HookKind Kind { get; set; }

  /// <summary>Gets or sets the script block to run. It receives the event as $_ and as its first argument.</summary>
  [Parameter(Mandatory = true, Position = 1)]
  public ScriptBlock Action { get; set; } = null!;

  /// <summary>Gets or sets a name. Registering the same kind and name again replaces the action.</summary>
  [Parameter]
  [ValidateNotNullOrWhiteSpace]
  public string? Name { get; set; }

  /// <summary>Gets or sets whether to return the registration.</summary>
  [Parameter]
  public SwitchParameter PassThru { get; set; }

  /// <inheritdoc />
  protected override void ProcessRecord() {
    var runspace = Runspace.DefaultRunspace!;
    var store = HookRegistry.For(runspace);
    var registration = store.Add(Kind, Action, Name);

    if (!store.Wirings.Connect(Kind, new ShellContext(runspace, SessionState, Host))) {
      WriteWarning(
        $"The {Kind} hook will not fire because this session has no interactive line reader. Import PSReadLine, then register the hook again.");
    }

    if (PassThru) {
      WriteObject(registration);
    }
  }
}
