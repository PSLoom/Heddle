// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.ComponentModel;
using System.Management.Automation;
using JetBrains.Annotations;
using PSLoom.Heddle.Runtime;

namespace PSLoom.Heddle;

/// <summary>Entry points for the functions the module installs. Not intended for direct use.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
[PublicAPI]
public static class HookBridge {
  /// <summary>Handles the engine idle event.</summary>
  public static void OnIdle()
    => Guard(static () => HookRegistry.ForCurrent().Wirings.Idle.OnEngineEvent());

  /// <summary>Handles the engine exiting event.</summary>
  public static void OnSessionExiting()
    => Guard(static () => HookRegistry.ForCurrent().Wirings.SessionExiting.OnEngineEvent());

  private static void Guard(Action action) {
    try {
      action();
    }
    catch (PipelineStoppedException) {
      throw;
    }
    catch (Exception) {
      // A failure here would break the prompt or the command line, so the shell continues without the hook.
    }
  }
}
