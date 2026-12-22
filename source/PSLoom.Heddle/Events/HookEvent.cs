// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using JetBrains.Annotations;

namespace PSLoom.Heddle.Events;

/// <summary>Provides the data shared by every hook event.</summary>
[PublicAPI]
public abstract class HookEvent {
  private protected HookEvent(HookKind kind)
    => Kind = kind;

  /// <summary>Gets the event that fired.</summary>
  public HookKind Kind { get; }

  /// <summary>Gets the moment the event fired.</summary>
  public DateTimeOffset Timestamp { get; } = DateTimeOffset.UtcNow;
}
