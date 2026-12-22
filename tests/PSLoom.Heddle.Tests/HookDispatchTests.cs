// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

namespace PSLoom.Heddle.Tests;

public sealed class HookDispatchTests {
  [Fact]
  public void The_event_is_available_as_the_variable_and_the_first_argument() {
    using var shell = new TestShell();
    shell.Run(
      "Set-Location /; Register-Hook DirectoryChanged { param($e) $global:log.Add([object]::ReferenceEquals($e, $_)); $global:log.Add($_.Kind) }; Set-Location $args[0]",
      Path.GetTempPath());
    Assert.Equal("True|DirectoryChanged", shell.Log());
  }

  [Theory]
  [InlineData("throw 'boom'")]
  [InlineData("Get-Item /heddle/missing")]
  public void A_failing_action_is_isolated_traced_and_warned_once(string failure) {
    using var shell = new TestShell();
    shell.Run(
      "Set-Location /; Register-Hook DirectoryChanged -Name bad ([scriptblock]::Create($args[0])); Register-Hook DirectoryChanged { $global:log.Add('next') }",
      failure);
    shell.Run("Set-Location $args[0]; Set-Location /", Path.GetTempPath());

    Assert.Empty(shell.Errors);
    Assert.Equal("next|next", shell.Log());
    Assert.Contains("DirectoryChanged hook 'bad' failed", Assert.Single(shell.Warnings), StringComparison.Ordinal);
    Assert.Equal([2], shell.Run("@(Trace-Hook | Where-Object Exception).Count"));
  }

  [Fact]
  public void An_action_that_triggers_its_own_event_is_not_reentered() {
    using var shell = new TestShell();
    shell.Run(
      "Set-Location /; Register-Hook DirectoryChanged { $global:log.Add('ran'); Set-Location / }; Set-Location $args[0]",
      Path.GetTempPath());
    Assert.Equal("ran", shell.Log());
  }

  [Fact]
  public void Output_goes_to_the_host_and_not_to_the_pipeline() {
    using var shell = new TestShell();
    var output = shell.Run("Set-Location /; Register-Hook DirectoryChanged { 'hello' }; Set-Location $args[0]",
      Path.GetTempPath());
    Assert.Empty(output);
    Assert.Contains("hello", shell.HostLines, StringComparer.Ordinal);
  }

  [Fact]
  public void A_slow_action_is_marked_in_the_trace() {
    using var shell = new TestShell();
    shell.Run("Set-Location /; Register-Hook DirectoryChanged { Start-Sleep -Milliseconds 250 }; Set-Location $args[0]",
      Path.GetTempPath());
    Assert.Equal([true], shell.Run("(Trace-Hook).Slow"));
  }

  [Fact]
  public void The_trace_keeps_the_200_most_recent_entries() {
    using var shell = new TestShell();
    shell.Run("Register-Hook DirectoryChanged { }; 1..101 | ForEach-Object { Set-Location /; Set-Location $args[0] }",
      Path.GetTempPath());
    Assert.Equal([200, 5], shell.Run("(Trace-Hook).Count; (Trace-Hook -Last 5).Count"));
  }
}
