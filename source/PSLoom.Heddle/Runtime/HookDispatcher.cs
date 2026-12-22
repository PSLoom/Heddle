// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Diagnostics;
using System.Management.Automation;
using System.Management.Automation.Host;
using PSLoom.Heddle.Events;

namespace PSLoom.Heddle.Runtime;

/// <summary>Runs the actions of an event, keeping failures away from the shell and from the other actions.</summary>
internal static class HookDispatcher {
  // Output goes to the host. $_ comes from the variable list, and the event is also the first argument.
  private const string RUNNER =
    """
    param($Action, $Variables, $Event)
    $ErrorActionPreference = 'Stop'
    $Action.InvokeWithContext($null, $Variables, $Event) | Microsoft.PowerShell.Core\Out-Host
    """;

  private readonly static TimeSpan _slowThreshold = TimeSpan.FromMilliseconds(200);

  public static void Dispatch(HookStore store, PSHost host, HookEvent hookEvent) {
    var registrations = store.Get(hookEvent.Kind);

    if (registrations.Count == 0 ||
        !store.TryEnter(hookEvent.Kind)) {
      return;
    }

    try {
      foreach (var registration in registrations) {
        Run(store, host, registration, hookEvent);

        if (hookEvent is CommandNotFoundEvent { Resolution: not null }) {
          return;
        }
      }
    }
    finally {
      store.Exit(hookEvent.Kind);
    }
  }

  private static void Run(HookStore store, PSHost host, HookRegistration registration, HookEvent hookEvent) {
    var timestamp = DateTimeOffset.UtcNow;
    var started = Stopwatch.GetTimestamp();
    Exception? failure = null;

    try {
      // Invoked directly instead of through a PowerShell instance, which the engine refuses while the session closes.
      ScriptBlock.Create(RUNNER).Invoke(registration.Action, new List<PSVariable> { new("_", hookEvent) }, hookEvent);
    }
    catch (PipelineStoppedException) {
      throw;
    }
    catch (Exception exception) {
      failure = Unwrap(exception);
    }

    var elapsed = Stopwatch.GetElapsedTime(started);
    var slow = elapsed > _slowThreshold;

    if (registration.Kind is not HookKind.Idle ||
        slow ||
        failure is not null) {
      store.Trace.Add(new HookTraceEntry {
        Kind = registration.Kind,
        RegistrationId = registration.Id,
        Name = registration.Name,
        Timestamp = timestamp,
        Elapsed = elapsed,
        Slow = slow,
        Exception = failure
      });
    }

    if (failure is null ||
        registration.HasWarned) {
      return;
    }

    registration.HasWarned = true;
    host.UI.WriteWarningLine(
      $"{registration.Kind} hook '{registration.Name ?? registration.Id.ToString()}' failed: {failure.Message} Run Trace-Hook for details.");
  }

  private static Exception Unwrap(Exception exception) {
    while (exception is MethodInvocationException { InnerException: { } inner }) exception = inner;

    return exception;
  }
}
