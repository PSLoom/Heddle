// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

namespace PSLoom.Heddle.EndToEnd.Tests;

public sealed class SessionTests {
  [Fact]
  public async Task Idle_fires_while_the_shell_waits() {
    await using var shell =
      await PwshSession.StartAsync(
        "$global:n = 0; Register-Hook Idle { if (++$global:n -le 2) { Log \"idle$global:n\" } }");
    await shell.WaitForLogAsync("idle1", "idle2");
  }

  [Fact]
  public async Task SessionExiting_fires_on_exit() {
    await using var shell = await PwshSession.StartAsync("Register-Hook SessionExiting { Log 'bye' }");
    await shell.SubmitAsync("exit");
    await shell.WaitForExitAsync();
    await shell.WaitForLogAsync("bye");
  }

  [Fact]
  public async Task A_failing_action_warns_and_the_session_continues() {
    await using var shell = await PwshSession.StartAsync("Register-Hook PreExecute -Name bad { throw 'boom' }");
    await shell.SubmitAsync("Log 'alive'");
    await shell.WaitForLogAsync("alive");
    await shell.WaitForScreenAsync("PreExecute hook 'bad' failed: boom");
  }

  [Fact]
  public async Task Cancelling_interrupts_a_running_action() {
    await using var shell = await PwshSession.StartAsync(
      "$null = mkdir sub; Register-Hook DirectoryChanged { Log 'start'; Start-Sleep -Seconds 60; Log 'late' }");
    await shell.SubmitAsync("cd sub");
    await shell.WaitForLogAsync("start");
    await shell.TypeAsync("\u0003");
    await shell.WaitForPromptAsync();
    await shell.SubmitAsync("Log 'free'");
    await shell.WaitForLogAsync("start", "free");
  }
}
