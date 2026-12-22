// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

namespace PSLoom.Heddle.Runtime;

/// <summary>Keeps the most recent invocations of one runspace.</summary>
internal sealed class HookTrace {
  internal const int CAPACITY = 200;
  private readonly Queue<HookTraceEntry> _entries = new();

  public void Add(HookTraceEntry entry) {
    if (_entries.Count == CAPACITY) {
      _entries.Dequeue();
    }

    _entries.Enqueue(entry);
  }

  public IReadOnlyList<HookTraceEntry> Snapshot()
    => [.. _entries];
}
