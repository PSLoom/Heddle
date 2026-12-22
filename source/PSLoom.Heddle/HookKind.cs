// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

namespace PSLoom.Heddle;

/// <summary>Identifies the shell event a hook reacts to.</summary>
public enum HookKind {
  /// <summary>The current location changed.</summary>
  DirectoryChanged,

  /// <summary>The prompt is about to be rendered.</summary>
  PrePrompt,

  /// <summary>An accepted command line is about to run.</summary>
  PreExecute,

  /// <summary>A command name could not be resolved.</summary>
  CommandNotFound,

  /// <summary>The shell is waiting for input with an empty command line.</summary>
  Idle,

  /// <summary>The session is exiting normally.</summary>
  SessionExiting
}
