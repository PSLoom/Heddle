// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using PSLoom.Heddle.Events;
using PSLoom.Heddle.Runtime;

namespace PSLoom.Heddle.Wiring;

internal sealed class ReadLineWiring(HookStore store) : IHookWiring {
  // The original must run first, because PSReadLine reads $? in its first statement.
  private const string WRAPPER =
    """
    [System.Diagnostics.DebuggerHidden()] param()
    $heddleLine = & ([PSLoom.Heddle.HookBridge]::OriginalReadLine)
    [PSLoom.Heddle.HookBridge]::OnReadLine($heddleLine)
    $heddleLine
    """;

  private readonly FunctionWrapper _function = new("PSConsoleHostReadLine", WRAPPER);
  private ShellContext? _shell;

  public ScriptBlock? Original => _function.Original;

  public bool Connect(ShellContext shell) {
    if (!_function.Install()) {
      return false;
    }

    _shell = shell;
    return true;
  }

  public void Disconnect() {
    if (_shell is not null) {
      _function.Uninstall();
      _shell = null;
    }
  }

  public void OnReadLine(string? line) {
    if (_shell is not null &&
        !string.IsNullOrWhiteSpace(line)) {
      HookDispatcher.Dispatch(store, _shell.Host, new PreExecuteEvent(line));
    }
  }
}
