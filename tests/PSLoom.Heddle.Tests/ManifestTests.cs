// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;

namespace PSLoom.Heddle.Tests;

public sealed class ManifestTests {
  [Fact]
  public void Every_cmdlet_is_exported() {
    var declared = typeof(HookKind).Assembly.GetTypes()
      .SelectMany(type => type.GetCustomAttributes(typeof(CmdletAttribute), false).Cast<CmdletAttribute>())
      .Select(cmdlet => $"{cmdlet.VerbName}-{cmdlet.NounName}")
      .Order(StringComparer.Ordinal);

    using var shell = new TestShell();
    Assert.Equal(declared, shell.Run("(Get-Command -Module PSLoom.Heddle).Name | Sort-Object").Cast<string>(),
      StringComparer.Ordinal);
  }

  [Fact]
  public void The_table_views_render() {
    using var shell = new TestShell();
    var text = Assert.Single(shell.Run("Register-Hook Idle -Name sample { 42 }; Get-Hook | Out-String -Width 200"));
    Assert.Matches("Kind +Name +Id +Action", Assert.IsType<string>(text));
  }

  [Fact]
  public void The_manifest_and_assembly_versions_match() {
    using var shell = new TestShell();
    var version = typeof(HookKind).Assembly.GetName().Version!.ToString(3);
    Assert.Equal([version], shell.Run("(Get-Module PSLoom.Heddle).Version.ToString()"));
  }
}
