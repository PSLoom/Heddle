// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using JetBrains.Annotations;

namespace PSLoom.Heddle.Events;

/// <summary>Provides the data of <see cref="HookKind.PreExecute" />.</summary>
[PublicAPI]
public sealed class PreExecuteEvent : HookEvent {
  internal PreExecuteEvent(string commandLine) : base(HookKind.PreExecute)
    => CommandLine = commandLine;

  /// <summary>Gets the accepted command line, with every line of a multi-line command.</summary>
  public string CommandLine { get; }
}
