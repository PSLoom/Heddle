// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

namespace PSLoom.Heddle.Tests;

public sealed class EngineWiringTests {
  [Fact]
  public void CommandNotFound_fires_once_and_the_first_resolution_wins() {
    using var shell = new TestShell();
    var output = shell.Run("""
      Register-Hook CommandNotFound { $global:log.Add($_.CommandName) }
      Register-Hook CommandNotFound { $_.ResolveWith({ "resolved $args" }) }
      Register-Hook CommandNotFound { $global:log.Add('never') }
      heddle-missing a b
      """);
    Assert.Equal(["resolved a b"], output);
    Assert.Equal("heddle-missing", shell.Log());
  }

  [Fact]
  public void CommandNotFound_ignores_the_implicit_get_lookup() {
    using var shell = new TestShell();
    shell.Run("Register-Hook CommandNotFound { $global:log.Add($_.CommandName) }; try { gti } catch { }");
    Assert.Equal("gti", shell.Log());
  }

  [Theory]
  [InlineData("Idle", "PowerShell.OnIdle")]
  [InlineData("SessionExiting", "PowerShell.Exiting")]
  public void Engine_events_dispatch_until_the_module_is_removed(string kind, string engineEvent) {
    using var shell = new TestShell();
    shell.Run(
      "Register-Hook $args[0] { $global:log.Add($_.Kind) }; $null = New-Event $args[1]; Start-Sleep -Milliseconds 20",
      kind, engineEvent);
    Assert.Equal(kind, shell.Log());
    shell.Run("Remove-Module PSLoom.Heddle; $null = New-Event $args[0]; Start-Sleep -Milliseconds 20", engineEvent);
    Assert.Equal(kind, shell.Log());
  }

  [Fact]
  public void Idle_invocations_are_not_traced_unless_slow_or_failed() {
    using var shell = new TestShell();
    shell.Run(
      "Register-Hook Idle { $global:log.Add('idle') }; $null = New-Event PowerShell.OnIdle; Start-Sleep -Milliseconds 20");
    Assert.Equal("idle", shell.Log());
    Assert.Empty(shell.Run("Trace-Hook"));
  }
}
