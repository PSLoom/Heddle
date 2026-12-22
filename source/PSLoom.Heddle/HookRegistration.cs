// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using JetBrains.Annotations;

namespace PSLoom.Heddle;

/// <summary>Describes a registered hook action.</summary>
[PublicAPI]
public sealed class HookRegistration {
  internal HookRegistration(HookKind kind, ScriptBlock action, string? name) {
    Kind = kind;
    Action = action;
    Name = name;
  }

  /// <summary>Gets the identifier of this registration.</summary>
  public Guid Id { get; } = Guid.NewGuid();

  /// <summary>Gets the event the action reacts to.</summary>
  public HookKind Kind { get; }

  /// <summary>Gets the optional name, unique within its kind.</summary>
  public string? Name { get; }

  /// <summary>Gets the script block that runs when the event fires.</summary>
  public ScriptBlock Action { get; }

  /// <summary>Gets the moment the action was registered.</summary>
  public DateTimeOffset RegisteredAt { get; } = DateTimeOffset.UtcNow;

  internal bool HasWarned { get; set; }
}
