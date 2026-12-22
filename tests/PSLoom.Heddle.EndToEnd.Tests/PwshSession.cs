// Copyright (c) Bruno Sales <me@baliestri.dev>. Licensed under the zlib/libpng License.
// See the LICENSE file in the repository root for full license text.

using System.Text;
using Porta.Pty;
using XTerm;
using XTerm.Options;

namespace PSLoom.Heddle.EndToEnd.Tests;

/// <summary>Drives a real interactive pwsh through a pseudoterminal.</summary>
internal sealed class PwshSession : IAsyncDisposable {
  private const int COLUMNS = 120;
  private const int ROWS = 40;
  private readonly static TimeSpan _timeout = TimeSpan.FromSeconds(15);
  private readonly string _directory = Directory.CreateTempSubdirectory("heddle-").FullName;
  private readonly Lock _gate = new();
  private readonly Terminal _terminal = new(new TerminalOptions { Cols = COLUMNS, Rows = ROWS });
  private IPtyConnection? _pty;
  private Task _reader = Task.CompletedTask;

  private string LogPath => Path.Combine(_directory, "log.txt");

  public async ValueTask DisposeAsync() {
    if (_pty is not null) {
      if (!_pty.HasExited) {
        _pty.Kill();
      }

      await _reader.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
      _pty.Dispose();
    }

    lock (_gate) {
      _terminal.Dispose();
    }

    await DeleteDirectoryAsync().ConfigureAwait(false);
  }

  /// <summary>Starts pwsh, imports the module, runs <paramref name="setup" />, and waits for the first prompt.</summary>
  public static async Task<PwshSession> StartAsync(string setup) {
    var session = new PwshSession();

    try {
      await session.LaunchAsync(setup).ConfigureAwait(false);
      return session;
    }
    catch {
      await session.DisposeAsync().ConfigureAwait(false);
      throw;
    }
  }

  /// <summary>Types text and presses Enter.</summary>
  public Task SubmitAsync(string text)
    => TypeAsync(text + "\r");

  public async Task TypeAsync(string text) {
    await _pty!.WriterStream.WriteAsync(Encoding.UTF8.GetBytes(text)).ConfigureAwait(false);
    await _pty.WriterStream.FlushAsync().ConfigureAwait(false);
  }

  /// <summary>Waits until the log written by the hook actions has exactly the expected lines.</summary>
  public Task WaitForLogAsync(params string[] expected)
    => WaitAsync(() => ReadLog().SequenceEqual(expected, StringComparer.Ordinal),
      () => $"Expected log: {string.Join(" | ", expected)}");

  /// <summary>Waits until the screen, without trailing spaces, contains the text.</summary>
  public Task WaitForScreenAsync(string text)
    => WaitAsync(() => Screen().Contains(text, StringComparison.Ordinal), () => $"Expected on screen: {text}");

  /// <summary>Waits until the last line is an empty prompt. Windows drops what is typed while a command is canceled.</summary>
  public Task WaitForPromptAsync()
    => WaitAsync(() => Screen().Split('\n')[^1] is "P>", () => "Expected an empty prompt.");

  public Task WaitForExitAsync()
    => WaitAsync(() => _pty!.HasExited, () => "Expected pwsh to exit.");

  private async Task LaunchAsync(string setup) {
    var script = Path.Combine(_directory, "init.ps1");
    var module = Path.Combine(AppContext.BaseDirectory, "PSLoom.Heddle.psd1");

    await File.WriteAllTextAsync(script, $$"""
      $ErrorActionPreference = 'Stop'
      if ($PSVersionTable.PSVersion -lt [version]'7.6') { throw "The end-to-end tests need pwsh 7.6 or later, found $($PSVersionTable.PSVersion)." }
      Import-Module PSReadLine
      Set-PSReadLineOption -HistorySaveStyle SaveNothing -PredictionSource None
      Import-Module '{{module}}'
      function global:Log($Text) { [System.IO.File]::AppendAllText('{{LogPath}}', "$Text`n") }
      function global:prompt { 'P> ' }
      {{setup}}
      $ErrorActionPreference = 'Continue'
      """).ConfigureAwait(false);

    _pty = await PtyProvider.SpawnAsync(new PtyOptions {
      Name = "heddle",
      App = FindPwsh(),
      CommandLine = ["-NoLogo", "-NoProfile", "-NoExit", "-File", script],
      Cwd = _directory,
      Cols = COLUMNS,
      Rows = ROWS,
      Environment = new Dictionary<string, string>(StringComparer.Ordinal) {
        ["TERM"] = "xterm-256color", ["POWERSHELL_UPDATECHECK"] = "Off", ["POWERSHELL_TELEMETRY_OPTOUT"] = "1"
      }
    }, CancellationToken.None).ConfigureAwait(false);

    // PSReadLine asks for the cursor position and waits for the terminal to answer.
    lock (_gate) {
      _terminal.DataReceived += (_, args) => _pty.WriterStream.Write(Encoding.UTF8.GetBytes(args.Data));
    }

    _reader = Task.Run(PumpAsync);
    await WaitForScreenAsync("P>").ConfigureAwait(false);
  }

  private async Task DeleteDirectoryAsync() {
    var deadline = DateTime.UtcNow + _timeout;

    while (true)
      try {
        Directory.Delete(_directory, true);
        return;
      }
      catch (IOException) when (DateTime.UtcNow < deadline) {
        // Windows keeps the working directory of pwsh locked until the killed process is gone.
        await Task.Delay(25).ConfigureAwait(false);
      }
  }

  private async Task PumpAsync() {
    var buffer = new byte[8192];

    try {
      while (await _pty!.ReaderStream.ReadAsync(buffer).ConfigureAwait(false) is var count and > 0)
        lock (_gate) {
          _terminal.Write(buffer.AsSpan(0, count));
        }
    }
    catch (Exception exception) when (exception is IOException or ObjectDisposedException) {
      // The pseudoterminal closes when pwsh exits.
    }
  }

  private async Task WaitAsync(Func<bool> condition, Func<string> describe) {
    var deadline = DateTime.UtcNow + _timeout;

    while (!condition()) {
      if (DateTime.UtcNow > deadline) {
        Assert.Fail($"{describe()}\nLog: {string.Join(" | ", ReadLog())}\nScreen:\n{Screen()}");
      }

      await Task.Delay(25).ConfigureAwait(false);
    }
  }

  private string[] ReadLog() {
    if (!File.Exists(LogPath)) {
      return [];
    }

    using var stream = new FileStream(LogPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
    using var reader = new StreamReader(stream);
    return reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries);
  }

  private string Screen() {
    lock (_gate) {
      return string.Join('\n', _terminal.GetVisibleLines().Select(line => line.TrimEnd())).TrimEnd();
    }
  }

  private static string FindPwsh() {
    var file = OperatingSystem.IsWindows() ? "pwsh.exe" : "pwsh";

    return (Environment.GetEnvironmentVariable("PATH") ?? string.Empty)
           .Split(Path.PathSeparator)
           .Select(directory => Path.Combine(directory, file))
           .FirstOrDefault(File.Exists) ??
           throw new InvalidOperationException("The end-to-end tests need pwsh 7.6 or later in PATH.");
  }
}
