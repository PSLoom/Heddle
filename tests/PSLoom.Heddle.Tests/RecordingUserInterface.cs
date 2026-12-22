// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Collections.ObjectModel;
using System.Management.Automation;
using System.Management.Automation.Host;
using System.Security;

namespace PSLoom.Heddle.Tests;

/// <summary>A user interface that keeps written lines and warnings.</summary>
internal sealed class RecordingUserInterface : PSHostUserInterface {
  public List<string> Lines { get; } = [];

  public List<string> Warnings { get; } = [];

  public override PSHostRawUserInterface? RawUI => null;

  public override void Write(string value)
    => Lines.Add(value);

  public override void Write(ConsoleColor foregroundColor, ConsoleColor backgroundColor, string value)
    => Lines.Add(value);

  public override void WriteLine(string value)
    => Lines.Add(value);

  public override void WriteWarningLine(string message)
    => Warnings.Add(message);

  public override void WriteDebugLine(string message) { }

  public override void WriteErrorLine(string value) { }

  public override void WriteProgress(long sourceId, ProgressRecord record) { }

  public override void WriteVerboseLine(string message) { }

  public override string ReadLine()
    => throw new NotSupportedException();

  public override SecureString ReadLineAsSecureString()
    => throw new NotSupportedException();

  public override Dictionary<string, PSObject> Prompt(string caption, string message,
    Collection<FieldDescription> descriptions)
    => throw new NotSupportedException();

  public override int PromptForChoice(string caption, string message, Collection<ChoiceDescription> choices,
    int defaultChoice)
    => throw new NotSupportedException();

  public override PSCredential PromptForCredential(string caption, string message, string userName, string targetName)
    => throw new NotSupportedException();

  public override PSCredential PromptForCredential(string caption, string message, string userName, string targetName,
    PSCredentialTypes allowedCredentialTypes, PSCredentialUIOptions options)
    => throw new NotSupportedException();
}
