// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

namespace PSLoom.Heddle.EndToEnd.Tests;

public sealed class CommandLineTests {
  [Fact]
  public async Task PreExecute_receives_each_accepted_command_once() {
    await using var shell =
      await PwshSession.StartAsync("Register-Hook PreExecute { Log ($_.CommandLine -replace \"`n\", '~') }");
    await shell.SubmitAsync("'one'");
    await shell.WaitForLogAsync("'one'");
    await shell.SubmitAsync("(1+1");
    await shell.WaitForScreenAsync(">>");
    await shell.SubmitAsync(")");
    await shell.WaitForLogAsync("'one'", "(1+1~)");
  }

  [Fact]
  public async Task PreExecute_ignores_blank_lines_and_cancelled_input() {
    await using var shell = await PwshSession.StartAsync("Register-Hook PreExecute { Log $_.CommandLine }");
    await shell.SubmitAsync("  ");
    await shell.TypeAsync("abandoned");
    await shell.WaitForScreenAsync("abandoned");
    await shell.TypeAsync("\u0003");
    await shell.WaitForScreenAsync("abandoned^C");
    await shell.SubmitAsync("'end'");
    await shell.WaitForLogAsync("'end'");
  }

  [Fact]
  public async Task CommandNotFound_can_resolve_a_mistyped_command() {
    await using var shell =
      await PwshSession.StartAsync(
        "Register-Hook CommandNotFound { Log $_.CommandName; $_.ResolveWith({ \"resolved:$args\" }) }");
    await shell.SubmitAsync("gti status");
    await shell.WaitForScreenAsync("resolved:status");
    await shell.WaitForLogAsync("gti");
  }

  [Fact]
  public async Task DirectoryChanged_fires_for_cd() {
    await using var shell =
      await PwshSession.StartAsync(
        "$null = mkdir sub; Register-Hook DirectoryChanged { Log (Split-Path $_.NewPath -Leaf) }");
    await shell.SubmitAsync("cd sub");
    await shell.WaitForLogAsync("sub");
  }
}
