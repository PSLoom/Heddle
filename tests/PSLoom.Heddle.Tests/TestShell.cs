// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using System.Management.Automation.Runspaces;
using Microsoft.PowerShell;

namespace PSLoom.Heddle.Tests;

/// <summary>A runspace with the built module imported through its manifest.</summary>
internal sealed class TestShell : IDisposable {
  private readonly RecordingHost _host = new();
  private readonly Runspace _runspace;

  public TestShell() {
    var state = InitialSessionState.CreateDefault2();

    if (OperatingSystem.IsWindows()) {
      // The default policy of a hosted runspace blocks the formatting file of the module.
      state.ExecutionPolicy = ExecutionPolicy.Bypass;
    }

    _runspace = RunspaceFactory.CreateRunspace(_host, state);
    _runspace.Open();

    Run(
      "Import-Module -Name $args[0] -ErrorAction Stop; $global:log = [System.Collections.Generic.List[object]]::new()",
      ManifestPath);

    if (Errors.Count > 0) {
      throw new InvalidOperationException($"The module was not imported: {Errors[0]}");
    }
  }

  private static string ManifestPath => Path.Combine(AppContext.BaseDirectory, "PSLoom.Heddle.psd1");

  public IReadOnlyList<string> HostLines => _host.Recorded.Lines;

  public IReadOnlyList<string> Warnings => _host.Recorded.Warnings;

  public IReadOnlyList<ErrorRecord> Errors { get; private set; } = [];

  public void Dispose()
    => _runspace.Dispose();

  public IReadOnlyList<object?> Run(string script, params object[] arguments) {
    using var shell = PowerShell.Create(_runspace);
    shell.AddScript(script);

    foreach (var argument in arguments) shell.AddArgument(argument);

    var output = shell.Invoke();
    Errors = [.. shell.Streams.Error];
    return [.. output.Select(item => item?.BaseObject)];
  }

  public string Log()
    => string.Join('|', Run("$global:log"));
}
