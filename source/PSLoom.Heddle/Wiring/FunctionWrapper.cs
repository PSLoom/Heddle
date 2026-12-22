// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;

namespace PSLoom.Heddle.Wiring;

/// <summary>Replaces a global function with a wrapper and remembers the original.</summary>
internal sealed class FunctionWrapper(string name, string wrapper) {
  private const string GET_SCRIPT =
    "param($Name) (Microsoft.PowerShell.Core\\Get-Command -Name $Name -CommandType Function -ErrorAction Ignore).ScriptBlock";

  private const string SET_SCRIPT =
    "param($Name, $Body) Microsoft.PowerShell.Management\\Set-Item -LiteralPath \"function:global:$Name\" -Value $Body -Force";

  private readonly ScriptBlock _wrapper = ScriptBlock.Create(wrapper);

  public ScriptBlock? Original { get; private set; }

  public bool Install() {
    var current = Current();

    if (current is null) {
      return false;
    }

    if (!IsWrapper(current)) {
      Original = current;
      Set(_wrapper);
    }

    return true;
  }

  public void Uninstall() {
    // When another tool wrapped this wrapper, it stays in place and keeps forwarding to the original.
    if (Original is not null &&
        Current() is { } current &&
        IsWrapper(current)) {
      Set(Original);
    }
  }

  private bool IsWrapper(ScriptBlock candidate)
    => string.Equals(candidate.ToString(), wrapper, StringComparison.Ordinal);

  private ScriptBlock? Current()
    => ScriptBlock.Create(GET_SCRIPT).Invoke(name).FirstOrDefault()?.BaseObject as ScriptBlock;

  private void Set(ScriptBlock body)
    => ScriptBlock.Create(SET_SCRIPT).Invoke(name, body);
}
