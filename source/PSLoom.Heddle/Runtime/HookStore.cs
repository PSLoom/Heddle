// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using PSLoom.Heddle.Wiring;

namespace PSLoom.Heddle.Runtime;

/// <summary>Holds the registrations, wirings, and trace of one runspace. Used only on its pipeline thread.</summary>
internal sealed class HookStore {
  private readonly HashSet<HookKind> _dispatching = [];
  private readonly List<HookRegistration> _registrations = [];

  public HookStore()
    => Wirings = new WiringSet(this);

  public HookTrace Trace { get; } = new();

  public WiringSet Wirings { get; }

  public HookRegistration Add(HookKind kind, ScriptBlock action, string? name) {
    var registration = new HookRegistration(kind, action, name);
    var index = name is null ? -1 : IndexOf(kind, name);

    if (index < 0) {
      _registrations.Add(registration);
    }
    else {
      _registrations[index] = registration;
    }

    return registration;
  }

  public bool Remove(Guid id)
    => _registrations.RemoveAll(registration => registration.Id == id) > 0;

  public bool Remove(HookKind kind, string name) {
    var index = IndexOf(kind, name);

    if (index < 0) {
      return false;
    }

    _registrations.RemoveAt(index);
    return true;
  }

  public IReadOnlyList<HookRegistration> Get(HookKind? kind = null)
    => [.. _registrations.Where(registration => kind is null || registration.Kind == kind)];

  public bool TryEnter(HookKind kind)
    => _dispatching.Add(kind);

  public void Exit(HookKind kind)
    => _dispatching.Remove(kind);

  private int IndexOf(HookKind kind, string name)
    => _registrations.FindIndex(registration
      => registration.Kind == kind && string.Equals(registration.Name, name, StringComparison.OrdinalIgnoreCase));
}
