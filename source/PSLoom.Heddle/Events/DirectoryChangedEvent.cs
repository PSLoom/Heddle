// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using JetBrains.Annotations;

namespace PSLoom.Heddle.Events;

/// <summary>Provides the data of <see cref="HookKind.DirectoryChanged" />.</summary>
[PublicAPI]
public sealed class DirectoryChangedEvent : HookEvent {
  internal DirectoryChangedEvent(PathInfo oldPath, PathInfo newPath) : base(HookKind.DirectoryChanged) {
    OldPath = oldPath;
    NewPath = newPath;
  }

  /// <summary>Gets the previous location.</summary>
  public PathInfo OldPath { get; }

  /// <summary>Gets the current location.</summary>
  public PathInfo NewPath { get; }
}
