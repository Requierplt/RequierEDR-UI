using System.Collections.ObjectModel;

namespace RequierEDR_X;

public sealed class ProcessNode
{
    public required string Name { get; init; }
    public int Pid { get; init; }
    public int ParentPid { get; init; }
    public DateTime CreatedUtc { get; init; }
    public string? CommandLine { get; init; }
    public string? ExePath { get; init; }
    public bool IsCluster { get; init; }
    public string? ClusterKey { get; init; }
    public ObservableCollection<ProcessNode> Children { get; } = new();

    public string PidLabel => $"PID {Pid} · PPID {ParentPid}";
    public string TimeText => CreatedUtc.ToLocalTime().ToString("HH:mm:ss");
    public string CommandText => string.IsNullOrWhiteSpace(CommandLine) ? "командная строка недоступна" : CommandLine!;

    public bool HasDeletedBinary => ExePath?.Contains("(deleted)", StringComparison.Ordinal) == true;

    public bool IsInterpreter =>
        Name is "bash" or "zsh" or "fish" or "sh" or "dash" or "python" or "python3" or "perl" or "ruby"
            or "curl" or "wget" or "bwrap" or "nc" or "ncat" or "socat" or "powershell" or "pwsh" or "cmd"
        || Name.StartsWith("python3.", StringComparison.Ordinal);
}
