// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Management.Automation;
using System.Management.Automation.Host;
using System.Management.Automation.Runspaces;

namespace PSLoom.Heddle.Runtime;

/// <summary>Holds the engine objects captured when a hook kind is connected.</summary>
internal sealed record ShellContext(Runspace Runspace, SessionState Session, PSHost Host);
