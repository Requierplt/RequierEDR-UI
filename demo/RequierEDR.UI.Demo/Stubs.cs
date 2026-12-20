using Avalonia.Layout;
using Avalonia.Media;

namespace RequierEDR_X
{
    public sealed record AccountLogEntry(string Date, string Action, string Device, string Status);
    public sealed record GardyBubble(string Text, IBrush BubbleBrush, HorizontalAlignment Align,
        IImage? Avatar, bool ShowAvatar, string Header, bool ShowHeader);
    public sealed record LogLine(string Text, IBrush Brush);
    public sealed record RansomAlertLine(string Time, string Level, string Title, string Detail, IBrush Brush);
}

namespace RequierEDR_X.Services
{
    public sealed record ShieldCheck(string Name, string Detail, string StateText, IBrush StateBrush);
}

namespace RequierEDR_X.Services.Scanning
{
    public enum Severity { Info, Low, Medium, High, Critical }

    public static class SeverityLabels
    {
        public static string ToRuLabel(this Severity severity) => severity switch
        {
            Severity.Critical => "критично",
            Severity.High => "высокий",
            Severity.Medium => "средний",
            Severity.Low => "низкий",
            _ => "инфо",
        };
    }

    public sealed record ScanFinding(string Title, string Detail, string Code, string Path,
        string Hash, Severity Severity);
}

namespace RequierEDR_X.Services.Network
{
    public sealed record ConnectionInfo(int Pid, string Process, string Protocol,
        string Local, string Remote, string State);
}

namespace RequierEDR_X.Services.Firewall
{
    public sealed record BlockEntry(string Value, string IpsText, string DateText);
}

namespace RequierEDR_X.Services.Lab
{
    public sealed record MentionItem(string Source, string Url, string SnippetText);
    public sealed record QuarantineItem(string FileName, string OriginalPath, string SizeText,
        string ThreatText, string DateText);
    public sealed record TriageDecision(string Process, string Action, string LabVerdict, string Reason);
}

namespace RequierEDR_X.Services.Updates
{
    public sealed record SoftwareUpdate(string Version, string ChannelText, string Platform,
        string Notes, string DateText);
}
