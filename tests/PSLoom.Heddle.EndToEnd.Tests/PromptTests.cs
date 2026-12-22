// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

namespace PSLoom.Heddle.EndToEnd.Tests;

public sealed class PromptTests {
  [Fact]
  public async Task PrePrompt_fires_before_every_prompt() {
    await using var shell =
      await PwshSession.StartAsync("$global:n = 0; Register-Hook PrePrompt { Log (++$global:n) }");
    await shell.WaitForLogAsync("1");
    await shell.SubmitAsync("'x'");
    await shell.WaitForLogAsync("1", "2");
  }

  [Fact]
  public async Task The_prompt_sees_the_status_of_the_last_command() {
    await using var shell = await PwshSession.StartAsync(
      "function global:prompt { \"[$? $global:LASTEXITCODE]P> \" }; Register-Hook PrePrompt { $global:LASTEXITCODE = 0; 'x' > $null }");
    await shell.SubmitAsync("pwsh -NoProfile -c 'exit 7'");
    await shell.WaitForScreenAsync("[False 7]P>");
    await shell.SubmitAsync("'fine'");
    await shell.WaitForScreenAsync("[True 7]P>");
  }

  [Fact]
  public async Task A_prompt_replaced_later_still_fires() {
    await using var shell = await PwshSession.StartAsync("Register-Hook PrePrompt { Log 'hook' }");
    await shell.WaitForLogAsync("hook");
    await shell.SubmitAsync("function prompt { 'NEW> ' }");
    await shell.WaitForScreenAsync("NEW>");
    await shell.SubmitAsync("'x'");
    await shell.WaitForLogAsync("hook", "hook");
  }

  [Fact]
  public async Task Removing_the_module_stops_the_hooks() {
    await using var shell =
      await PwshSession.StartAsync(
        "Register-Hook PrePrompt { Log 'hook' }; Register-Hook PreExecute { Log $_.CommandLine }");
    await shell.WaitForLogAsync("hook");
    await shell.SubmitAsync("Remove-Module PSLoom.Heddle");
    await shell.SubmitAsync("Log 'done'");
    await shell.WaitForLogAsync("hook", "Remove-Module PSLoom.Heddle", "done");
  }
}
