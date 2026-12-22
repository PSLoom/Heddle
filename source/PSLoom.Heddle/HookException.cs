// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;

namespace PSLoom.Heddle;

/// <summary>Represents a failure of a hook cmdlet.</summary>
public sealed class HookException : Exception {
  private readonly ErrorCategory _category;
  private readonly string _errorId;
  private readonly object? _target;

  internal HookException(string message, string errorId, ErrorCategory category, object? target) : base(message) {
    _errorId = errorId;
    _category = category;
    _target = target;
  }

  internal ErrorRecord ToErrorRecord()
    => new(this, _errorId, _category, _target);
}
