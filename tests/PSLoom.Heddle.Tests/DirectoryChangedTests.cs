// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

namespace PSLoom.Heddle.Tests;

public sealed class DirectoryChangedTests {
  [Fact]
  public void DirectoryChanged_reports_both_paths_and_ignores_the_same_directory() {
    using var shell = new TestShell();
    var temp = Path.TrimEndingDirectorySeparator(Path.GetTempPath());
    shell.Run(
      "Set-Location /; $global:root = $PWD.Path; Register-Hook DirectoryChanged { $global:log.Add(($_.OldPath.Path -eq $global:root)); $global:log.Add($_.NewPath.Path) }; Set-Location $args[0]; Set-Location $args[0]",
      temp);
    Assert.Equal($"True|{temp}", shell.Log());
  }

  [Fact]
  public void DirectoryChanged_keeps_an_existing_handler() {
    using var shell = new TestShell();
    shell.Run(
      "Set-Location /; $ExecutionContext.InvokeCommand.LocationChangedAction = { $global:log.Add('existing') }; Register-Hook DirectoryChanged { $global:log.Add('hook') }; Set-Location $args[0]; Remove-Module PSLoom.Heddle; Set-Location /",
      Path.GetTempPath());
    Assert.Equal("existing|hook|existing", shell.Log());
  }
}
