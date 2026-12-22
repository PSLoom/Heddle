// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using JetBrains.Annotations;

namespace PSLoom.Heddle.Events;

/// <summary>Provides the data of <see cref="HookKind.CommandNotFound" />.</summary>
[PublicAPI]
public sealed class CommandNotFoundEvent : HookEvent {
  internal CommandNotFoundEvent(string commandName) : base(HookKind.CommandNotFound)
    => CommandName = commandName;

  /// <summary>Gets the name that could not be resolved.</summary>
  public string CommandName { get; }

  internal ScriptBlock? Resolution { get; private set; }

  /// <summary>Runs <paramref name="command" /> in place of the missing command and skips the remaining actions.</summary>
  /// <param name="command">The script block that receives the original arguments.</param>
  public void ResolveWith(ScriptBlock command) {
    ArgumentNullException.ThrowIfNull(command);
    Resolution = command;
  }
}
