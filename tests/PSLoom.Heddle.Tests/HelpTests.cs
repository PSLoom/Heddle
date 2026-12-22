// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

namespace PSLoom.Heddle.Tests;

public sealed class HelpTests {
  [Theory]
  [InlineData("Get-Hook")]
  [InlineData("Register-Hook")]
  [InlineData("Trace-Hook")]
  [InlineData("Unregister-Hook")]
  public void Every_cmdlet_and_parameter_is_documented(string cmdlet) {
    using var shell = new TestShell();

    var gaps = shell.Run(
      """
      $help = Get-Help $args[0] -Full
      if (-not $help.examples) { 'examples' }
      if ($help.Synopsis -match '\[-') { 'synopsis' }
      $documented = @($help.parameters.parameter.name)
      $common = [System.Management.Automation.PSCmdlet]::CommonParameters
      (Get-Command $args[0]).Parameters.Keys | Where-Object { $_ -notin $common -and $_ -notin $documented }
      """,
      cmdlet);

    Assert.Empty(gaps);
  }

  [Fact]
  public void The_about_topic_covers_every_event() {
    using var shell = new TestShell();
    var text = Assert.IsType<string>(Assert.Single(shell.Run("Get-Help about_PSLoom_Heddle | Out-String")));
    Assert.All(Enum.GetNames<HookKind>(), kind => Assert.Contains(kind, text, StringComparison.Ordinal));
  }
}
