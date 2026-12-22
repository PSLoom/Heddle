// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

namespace PSLoom.Heddle.Tests;

public sealed class FunctionWiringTests {
  private const string FAKE_READER =
    "function global:PSConsoleHostReadLine { $global:nextLine }; function global:prompt { \"$? $global:LASTEXITCODE> \" }; ";

  [Fact]
  public void Importing_the_module_changes_no_function() {
    using var shell = new TestShell();
    Assert.Equal([false], shell.Run("$function:prompt.ToString().Contains('HookBridge')"));
  }

  [Fact]
  public void PrePrompt_runs_before_the_original_prompt() {
    using var shell = new TestShell();
    var output = shell.Run(FAKE_READER + "Register-Hook PrePrompt { $global:log.Add('hook'); 'noise' }; prompt");
    Assert.Equal(["True > "], output);
    Assert.Equal("hook", shell.Log());
  }

  [Fact]
  public void PrePrompt_preserves_the_status_and_the_exit_code() {
    using var shell = new TestShell();
    var output = shell.Run(FAKE_READER +
                           "$global:LASTEXITCODE = 7; Register-Hook PrePrompt { $global:LASTEXITCODE = 0 }; Get-Item /heddle/missing -ErrorAction Ignore; prompt; prompt");
    Assert.Equal(["False 7> ", "True 7> "], output);
  }

  [Fact]
  public void PreExecute_receives_accepted_lines_and_ignores_blank_ones() {
    using var shell = new TestShell();
    var output = shell.Run(FAKE_READER +
                           "Register-Hook PreExecute { $global:log.Add($_.CommandLine) }; foreach ($global:nextLine in 'one', '  ', '', \"two`nthree\") { PSConsoleHostReadLine }");
    Assert.Equal(["one", "  ", "", "two\nthree"], output);
    Assert.Equal("one|two\nthree", shell.Log());
  }

  [Fact]
  public void PreExecute_warns_when_there_is_no_line_reader() {
    using var shell = new TestShell();
    // Otherwise, looking for the reader loads the PSReadLine installed on the machine.
    shell.Run("$global:PSModuleAutoLoadingPreference = 'None'; Register-Hook PreExecute { }");
    Assert.Contains("no interactive line reader", Assert.Single(shell.Warnings), StringComparison.Ordinal);
  }

  [Fact]
  public void A_replaced_prompt_is_wrapped_again_after_the_next_read() {
    using var shell = new TestShell();
    var output = shell.Run(FAKE_READER +
                           "Register-Hook PrePrompt { $global:log.Add('hook') }; $null = PSConsoleHostReadLine; function global:prompt { 'new> ' }; prompt; $null = PSConsoleHostReadLine; prompt");
    Assert.Equal(["new> ", "new> "], output);
    Assert.Equal("hook", shell.Log());
  }

  [Fact]
  public void A_prompt_that_wraps_the_module_wrapper_is_not_wrapped_twice() {
    using var shell = new TestShell();
    shell.Run(FAKE_READER +
              "Register-Hook PrePrompt { $global:log.Add('hook') }; $global:inner = $function:prompt; function global:prompt { & $global:inner }; 1..2 | ForEach-Object { $null = prompt; $null = PSConsoleHostReadLine }");
    Assert.Equal("hook|hook", shell.Log());
  }

  [Fact]
  public void Registering_twice_does_not_recurse() {
    using var shell = new TestShell();
    Assert.Equal(["True > "],
      shell.Run(FAKE_READER + "Register-Hook PrePrompt { }; Register-Hook PrePrompt { }; prompt"));
  }

  [Fact]
  public void Removing_the_module_restores_both_functions() {
    using var shell = new TestShell();
    var output = shell.Run(FAKE_READER +
                           "$p = \"$function:prompt\"; $r = \"$function:PSConsoleHostReadLine\"; Register-Hook PrePrompt { }; Remove-Module PSLoom.Heddle; \"$function:prompt\" -eq $p; \"$function:PSConsoleHostReadLine\" -eq $r");
    Assert.Equal([true, true], output);
  }

  [Fact]
  public void A_wrapper_kept_by_another_tool_only_forwards_after_removal() {
    using var shell = new TestShell();
    var output = shell.Run(FAKE_READER +
                           "Register-Hook PrePrompt { $global:log.Add('hook') }; $global:inner = $function:prompt; function global:prompt { & $global:inner }; Remove-Module PSLoom.Heddle; prompt");
    Assert.Equal(["True > "], output);
    Assert.Empty(shell.Log());
  }
}
