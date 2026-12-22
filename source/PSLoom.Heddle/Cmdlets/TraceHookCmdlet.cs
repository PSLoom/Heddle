// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using JetBrains.Annotations;
using PSLoom.Heddle.Runtime;

namespace PSLoom.Heddle.Cmdlets;

/// <summary>Lists recent hook invocations, oldest first.</summary>
[Cmdlet(VerbsDiagnostic.Trace, "Hook")]
[OutputType(typeof(HookTraceEntry))]
[PublicAPI]
public sealed class TraceHookCmdlet : PSCmdlet {
  /// <summary>Gets or sets how many of the most recent invocations to return.</summary>
  [Parameter(Position = 0)]
  [ValidateRange(1, HookTrace.CAPACITY)]
  public int Last { get; set; } = HookTrace.CAPACITY;

  /// <inheritdoc />
  protected override void ProcessRecord()
    => WriteObject(HookRegistry.ForCurrent().Trace.Snapshot().TakeLast(Last), true);
}
