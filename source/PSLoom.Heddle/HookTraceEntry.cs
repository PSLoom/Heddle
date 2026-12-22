// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using JetBrains.Annotations;

namespace PSLoom.Heddle;

/// <summary>Records one invocation of a hook action.</summary>
[PublicAPI]
public sealed record HookTraceEntry {
  /// <summary>Gets the event that fired.</summary>
  public required HookKind Kind { get; init; }

  /// <summary>Gets the identifier of the registration that ran.</summary>
  public required Guid RegistrationId { get; init; }

  /// <summary>Gets the name of the registration, if any.</summary>
  public string? Name { get; init; }

  /// <summary>Gets the moment the action started.</summary>
  public required DateTimeOffset Timestamp { get; init; }

  /// <summary>Gets how long the action ran.</summary>
  public required TimeSpan Elapsed { get; init; }

  /// <summary>Gets whether the action exceeded the 200 ms threshold.</summary>
  public required bool Slow { get; init; }

  /// <summary>Gets the exception that ended the action, if any.</summary>
  public Exception? Exception { get; init; }
}
