// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using PSLoom.Heddle.Events;
using PSLoom.Heddle.Runtime;

namespace PSLoom.Heddle.Wiring;

internal sealed class PromptWiring(HookStore store) : IHookWiring {
  // $? must be read first and set last, because every statement resets it.
  private const string WRAPPER =
    """
    [System.Diagnostics.DebuggerHidden()] param()
    $heddleSucceeded = $?
    $heddleExitCode = Microsoft.PowerShell.Utility\Get-Variable -Name LASTEXITCODE -Scope Global -ValueOnly -ErrorAction Ignore
    [PSLoom.Heddle.HookBridge]::OnPrompt()
    if ($null -ne $heddleExitCode) { $global:LASTEXITCODE = $heddleExitCode }
    $heddleOriginal = [PSLoom.Heddle.HookBridge]::OriginalPrompt
    if (-not $heddleSucceeded) { Microsoft.PowerShell.Utility\Write-Error 'restore' -ErrorAction Ignore }
    & $heddleOriginal
    """;

  private readonly FunctionWrapper _function = new("prompt", WRAPPER);
  private bool _ran;
  private ShellContext? _shell;

  public ScriptBlock? Original => _function.Original;

  public bool Connect(ShellContext shell) {
    if (!_function.Install()) {
      return false;
    }

    _shell = shell;
    _ran = true;
    return true;
  }

  public void Disconnect() {
    if (_shell is not null) {
      _function.Uninstall();
      _shell = null;
    }
  }

  public void OnPrompt() {
    _ran = true;

    if (_shell is not null) {
      HookDispatcher.Dispatch(store, _shell.Host, new PrePromptEvent());
    }
  }

  /// <summary>Wraps the prompt again when it was replaced, which shows as a read that no wrapper run preceded.</summary>
  public void Recover() {
    if (_shell is not null &&
        !_ran) {
      _function.Install();
    }

    _ran = false;
  }
}
