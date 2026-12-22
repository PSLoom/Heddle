// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using JetBrains.Annotations;

namespace PSLoom.Heddle.Events;

/// <summary>Provides the data of <see cref="HookKind.SessionExiting" />.</summary>
[PublicAPI]
public sealed class SessionExitingEvent : HookEvent {
  internal SessionExitingEvent() : base(HookKind.SessionExiting) { }
}
