// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

namespace PSLoom.Heddle.Tests;

public sealed class HookRegistrationTests {
  [Fact]
  public void Hooks_are_listed_in_registration_order() {
    using var shell = new TestShell();
    var names = shell.Run(
      "'a', 'b', 'c' | ForEach-Object { Register-Hook DirectoryChanged -Name $_ { } }; (Get-Hook).Name");
    Assert.Equal(["a", "b", "c"], names);
  }

  [Fact]
  public void Registering_the_same_kind_and_name_replaces_the_action_in_place() {
    using var shell = new TestShell();
    var hooks = shell.Run(
      "Register-Hook Idle -Name a { 1 }; Register-Hook Idle -Name b { 2 }; Register-Hook Idle -Name A { 3 }; Get-Hook | ForEach-Object { \"$($_.Name)$($_.Action)\" }");
    Assert.Equal(["A 3 ", "b 2 "], hooks);
  }

  [Fact]
  public void The_same_name_is_independent_between_kinds() {
    using var shell = new TestShell();
    Assert.Equal([2],
      shell.Run(
        "Register-Hook Idle -Name a { }; Register-Hook DirectoryChanged -Name a { }; (Get-Hook -Name a).Count"));
  }

  [Fact]
  public void Register_returns_the_registration_only_with_PassThru() {
    using var shell = new TestShell();
    Assert.Empty(shell.Run("Register-Hook Idle { }"));
    Assert.IsType<HookRegistration>(Assert.Single(shell.Run("Register-Hook Idle { } -PassThru")));
  }

  [Fact]
  public void Unregister_removes_by_name_and_through_the_pipeline() {
    using var shell = new TestShell();
    shell.Run(
      "Register-Hook Idle -Name a { }; Register-Hook Idle -Name b { }; Register-Hook Idle { }; Unregister-Hook Idle a");
    Assert.Equal([2], shell.Run("(Get-Hook).Count"));
    Assert.Empty(shell.Run("Get-Hook | Unregister-Hook; Get-Hook"));
  }

  [Fact]
  public void Unregistering_a_missing_hook_writes_a_non_terminating_error() {
    using var shell = new TestShell();
    Assert.Equal(["continued"], shell.Run("Unregister-Hook Idle missing; 'continued'"));
    Assert.StartsWith("HookNotFound", Assert.Single(shell.Errors).FullyQualifiedErrorId, StringComparison.Ordinal);
  }

  [Fact]
  public void Hooks_do_not_cross_runspaces() {
    using var first = new TestShell();
    using var second = new TestShell();
    first.Run("Register-Hook Idle { }");
    Assert.Empty(second.Run("Get-Hook"));
  }
}
