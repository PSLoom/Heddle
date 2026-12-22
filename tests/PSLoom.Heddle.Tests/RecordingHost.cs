// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Globalization;
using System.Management.Automation.Host;

namespace PSLoom.Heddle.Tests;

/// <summary>A host that keeps what the module writes to it.</summary>
internal sealed class RecordingHost : PSHost {
  public RecordingUserInterface Recorded { get; } = new();

  public override CultureInfo CurrentCulture => CultureInfo.InvariantCulture;

  public override CultureInfo CurrentUICulture => CultureInfo.InvariantCulture;

  public override Guid InstanceId { get; } = Guid.NewGuid();

  public override string Name => nameof(RecordingHost);

  public override PSHostUserInterface UI => Recorded;

  public override Version Version { get; } = new(1, 0);

  public override void EnterNestedPrompt() { }

  public override void ExitNestedPrompt() { }

  public override void NotifyBeginApplication() { }

  public override void NotifyEndApplication() { }

  public override void SetShouldExit(int exitCode) { }
}
