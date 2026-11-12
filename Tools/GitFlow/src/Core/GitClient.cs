// IMPORTANT: This script must comply with GeurtsGameForgeCommandments/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeCommandments/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
using System.Diagnostics;
using System.Text;

namespace GeurtsGameForge.GitFlow;

/// <summary>Returns complete bounded command output separately from its real process exit code.</summary>
public sealed record CommandResult(int ExitCode, string StandardOutput, string StandardError);

/// <summary>Runs fixed read-only Git operations with bounded output, cancellation and hidden noninteractive children.</summary>
public sealed class GitClient(DiagnosticLog diagnostics)
{
    private const int MaximumOutputCharacters = 4 * 1024 * 1024;

    /// <summary>Validates the executable by asking Git for its locally installed version.</summary>
    public async Task<string> VersionAsync(ApplicationPreferences preferences, CancellationToken cancellationToken = default)
    {
        var result = await RunAsync(Environment.CurrentDirectory, preferences, ["--version"], cancellationToken);
        RequireSuccess(result);
        return result.StandardOutput.Trim();
    }

    /// <summary>Resolves a selected directory to a real non-bare working tree without initializing anything.</summary>
    public async Task<string> ResolveRepositoryAsync(string directory, ApplicationPreferences preferences,
        CancellationToken cancellationToken = default)
    {
        if (!Directory.Exists(directory)) throw new DirectoryNotFoundException("The selected repository folder is unavailable.");
        var result = await RunAsync(directory, preferences, ["rev-parse", "--show-toplevel"], cancellationToken);
        RequireSuccess(result);
        return Path.TrimEndingDirectorySeparator(Path.GetFullPath(result.StandardOutput.TrimEnd('\r', '\n')));
    }

    /// <summary>Collects local status, cached branch metadata, registered worktrees and queue-reservation presence.</summary>
    public async Task<RepositorySnapshot> InspectAsync(RepositoryRegistration repository, ApplicationPreferences preferences,
        CancellationToken cancellationToken = default)
    {
        var root = await ResolveRepositoryAsync(repository.Path, preferences, cancellationToken);
        // These independent commands never refresh remote refs or acquire the queue engine's ownership.
        var statusTask = RunAsync(root, preferences, ["status", "--porcelain=v1", "-z", "--untracked-files=normal"], cancellationToken);
        var branchTask = RunAsync(root, preferences, ["symbolic-ref", "--quiet", "--short", "HEAD"], cancellationToken);
        var commitTask = RunAsync(root, preferences, ["rev-parse", "--verify", "HEAD"], cancellationToken);
        var commonTask = RunAsync(root, preferences, ["rev-parse", "--path-format=absolute", "--git-common-dir"], cancellationToken);
        var branchesTask = RunAsync(root, preferences, ["for-each-ref", "--format=%(refname:short)", "refs/heads/", "refs/remotes/"], cancellationToken);
        var worktreesTask = RunAsync(root, preferences, ["worktree", "list", "--porcelain", "-z"], cancellationToken);
        var defaultTask = RunAsync(root, preferences, ["for-each-ref", "--format=%(symref)", "refs/remotes/"], cancellationToken);
        var trackingTask = RunAsync(root, preferences, ["rev-list", "--left-right", "--count", "HEAD...@{upstream}"], cancellationToken);
        await Task.WhenAll(statusTask, branchTask, commitTask, commonTask, branchesTask, worktreesTask, defaultTask, trackingTask);
        foreach (var result in new[] { statusTask.Result, commonTask.Result, branchesTask.Result, worktreesTask.Result, defaultTask.Result })
            RequireSuccess(result);
        if (branchTask.Result.ExitCode is not (0 or 1)) RequireSuccess(branchTask.Result);
        var branch = branchTask.Result.ExitCode == 0 ? branchTask.Result.StandardOutput.Trim() : "Detached HEAD";
        var commit = commitTask.Result.ExitCode == 0 ? commitTask.Result.StandardOutput.Trim() : null;
        if (commit is null && branchTask.Result.ExitCode != 0) RequireSuccess(commitTask.Result);
        var defaults = Lines(defaultTask.Result.StandardOutput).Distinct().ToArray();
        var defaultBranch = defaults.Length == 1 ? defaults[0] : "Unknown — no unique cached remote HEAD";
        var tracking = trackingTask.Result.ExitCode == 0
            ? trackingTask.Result.StandardOutput.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries) : [];
        var common = commonTask.Result.StandardOutput.TrimEnd('\r', '\n');
        var queue = File.Exists(Path.Combine(common, "gameforge_queue", "configuration.json"))
            ? "Existing publisher reservation detected. Queue health and remote ownership have not been checked."
            : "No local modern publisher reservation found. Remote and legacy queue state have not been checked.";
        return new RepositorySnapshot(root, common, branch, commit, defaultBranch,
            tracking.Length == 2 ? int.Parse(tracking[0]) : null, tracking.Length == 2 ? int.Parse(tracking[1]) : null,
            ParseStatus(statusTask.Result.StandardOutput), Lines(branchesTask.Result.StandardOutput),
            ParseWorktrees(worktreesTask.Result.StandardOutput), queue, DateTimeOffset.Now);
    }

    /// <summary>Parses NUL-separated status so spaces, renames and unusual filenames retain their exact identities.</summary>
    public static IReadOnlyList<ChangedFile> ParseStatus(string porcelain)
    {
        var entries = porcelain.Split('\0');
        var files = new List<ChangedFile>();
        for (var index = 0; index < entries.Length; index++)
        {
            var entry = entries[index];
            if (entry.Length == 0) continue;
            if (entry.Length < 4 || entry[2] != ' ') throw new InvalidDataException("Git returned malformed status output.");
            string? original = null;
            if (entry[0] is 'R' or 'C' || entry[1] is 'R' or 'C')
            {
                if (++index >= entries.Length || entries[index].Length == 0)
                    throw new InvalidDataException("Git returned a rename without its original path.");
                original = entries[index];
            }
            files.Add(new ChangedFile(entry[3..], entry[0], entry[1], original));
        }
        return files;
    }

    /// <summary>Parses worktree records without following, adopting, pruning or deleting their directories.</summary>
    public static IReadOnlyList<WorktreeObservation> ParseWorktrees(string porcelain)
    {
        var result = new List<WorktreeObservation>();
        string? path = null;
        var branch = "Detached / bare";
        var locked = false;
        var prunable = false;
        foreach (var line in porcelain.Split('\0'))
        {
            if (line.Length == 0)
            {
                if (path is not null) result.Add(new WorktreeObservation(path, branch, locked, prunable));
                path = null; branch = "Detached / bare"; locked = false; prunable = false;
            }
            else if (line.StartsWith("worktree ", StringComparison.Ordinal)) path = line[9..];
            else if (line.StartsWith("branch ", StringComparison.Ordinal)) branch = line[7..];
            else if (line.StartsWith("locked", StringComparison.Ordinal)) locked = true;
            else if (line.StartsWith("prunable", StringComparison.Ordinal)) prunable = true;
        }
        return result;
    }

    /// <summary>Executes Git without a shell; output overflow, timeout and cancellation never become success.</summary>
    private async Task<CommandResult> RunAsync(string root, ApplicationPreferences preferences,
        IReadOnlyList<string> arguments, CancellationToken cancellationToken)
    {
        preferences.Validate();
        var start = new ProcessStartInfo(preferences.GitExecutable)
        {
            WorkingDirectory = root, UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true, RedirectStandardInput = true,
            StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
        };
        foreach (var key in start.Environment.Keys.Where(key => key.StartsWith("GIT_", StringComparison.OrdinalIgnoreCase)).ToArray())
            start.Environment.Remove(key);
        start.Environment["GIT_TERMINAL_PROMPT"] = "0";
        start.Environment["GCM_INTERACTIVE"] = "Never";
        start.Environment["GIT_PAGER"] = "cat";
        start.Environment["GIT_OPTIONAL_LOCKS"] = "0";
        foreach (var argument in new[] { "--no-optional-locks", "-c", "core.fsmonitor=false", "-c", "core.untrackedCache=false" }.Concat(arguments))
            start.ArgumentList.Add(argument);
        var operation = "git " + string.Join(' ', arguments);
        diagnostics.Write("INFO", operation, "Started local read.", root);
        var clock = Stopwatch.StartNew();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(preferences.OperationTimeoutSeconds));
        using var process = new Process { StartInfo = start };
        try
        {
            process.Start();
            process.StandardInput.Close();
            var outputTask = ReadBoundedAsync(process.StandardOutput, timeout.Token);
            var errorTask = ReadBoundedAsync(process.StandardError, timeout.Token);
            try
            {
                await process.WaitForExitAsync(timeout.Token);
                await Task.WhenAll(outputTask, errorTask);
            }
            catch
            {
                if (!process.HasExited) process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync(CancellationToken.None);
                try { await Task.WhenAll(outputTask, errorTask); }
                catch (OperationCanceledException) { /* Both readers belong to this cancelled command. */ }
                throw;
            }
            var output = outputTask.Result;
            var error = errorTask.Result;
            if (output.Overflow || error.Overflow) throw new InvalidDataException("Git output exceeded the inspection limit; no partial status was accepted.");
            var result = new CommandResult(process.ExitCode, output.Text, error.Text);
            diagnostics.Write(result.ExitCode == 0 ? "INFO" : "NOTICE", operation,
                $"stdout: {result.StandardOutput}\nstderr: {result.StandardError}", root, result.ExitCode, clock.ElapsedMilliseconds);
            return result;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            diagnostics.Write("ERROR", operation, "Timed out. Prior observations remain dated; refresh explicitly to inspect again.", root,
                durationMilliseconds: clock.ElapsedMilliseconds);
            throw new TimeoutException("Git inspection exceeded its configured timeout.");
        }
        catch (Exception exception)
        {
            diagnostics.Write("ERROR", operation, exception.Message, root, durationMilliseconds: clock.ElapsedMilliseconds);
            throw;
        }
    }

    /// <summary>Drains child pipes fully while bounding retained memory and detecting incomplete evidence.</summary>
    private static async Task<(string Text, bool Overflow)> ReadBoundedAsync(StreamReader reader, CancellationToken cancellationToken)
    {
        var buffer = new char[8192];
        var retained = new StringBuilder();
        var overflow = false;
        int count;
        while ((count = await reader.ReadAsync(buffer.AsMemory(), cancellationToken)) > 0)
        {
            var available = MaximumOutputCharacters - retained.Length;
            if (count > available) overflow = true;
            if (available > 0) retained.Append(buffer, 0, Math.Min(count, available));
        }
        return (retained.ToString(), overflow);
    }

    /// <summary>Reports command failures with redacted stderr and an actionable preservation instruction.</summary>
    private static void RequireSuccess(CommandResult result)
    {
        if (result.ExitCode != 0)
            throw new InvalidOperationException($"Git returned exit {result.ExitCode}: {DiagnosticLog.Redact(result.StandardError.Trim())}");
    }

    /// <summary>Splits ordinary ref output; filename-bearing outputs use the separate NUL parsers.</summary>
    private static string[] Lines(string text) => text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
}
