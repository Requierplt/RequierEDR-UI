using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace RequierEDR.UI.Demo;

public partial class DemoWindow : Window
{
    private static readonly (string Tag, string Page)[] NavPages =
    {
        ("status", "StatusPage"), ("processes", "ProcessesPage"), ("virus-scans", "VirusScanPage"),
        ("core-shields", "CoreShieldsPage"), ("quarantine", "QuarantinePage"), ("ransomware", "RansomwarePage"),
        ("firewall", "FirewallPage"), ("network", "NetworkInspectorPage"), ("updater", "UpdaterPage"),
        ("dnd", "DndPage"), ("hack-check", "HackCheckPage"), ("gardy", "GardyPage"),
    };

    public DemoWindow()
    {
        AvaloniaXamlLoader.Load(this);
        if (this.FindControl<RequierEDR_X.Controls.ProcessGraphControl>("ProcessGraph") is { } graph)
            graph.SetGraph(new[] { GraphMock.Tree() }, "");
    }

    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void Account_Click(object? sender, RoutedEventArgs e)
    {
        foreach (var (_, page) in NavPages)
            if (this.FindControl<Control>(page) is { } control)
                control.IsVisible = false;
        if (this.FindControl<Control>("AccountPage") is { } account)
            account.IsVisible = true;
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void ApplyFirewall_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void AskGardyAboutQuarantine_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void BlockList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void BlockValue_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void CallGardy_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void CancelHeartBlock_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void ChangeMode_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void CheckUpdates_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void ClearBlocklist_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void ClearChat_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void ClearFirewallRules_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void ClearRansomAlerts_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void CloseGardy_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void ConfirmHeartBlock_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void ContactSupport_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void CopyBlockedMac_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void CopyFindingHash_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void CopyInvite_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void CreateInvite_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void DeleteAllQuarantine_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void DeleteQuarantine_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void DndRestart_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void DownloadUpdate_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void FileScanResults_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void FocusMode_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void GardyPageSend_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void GardyQuickScan_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void GardySend_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void KillRansomProcesses_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void ModeSelect_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void Nav_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string tag } button)
            return;
        foreach (var other in this.GetVisualDescendants().OfType<Button>().Where(b => b.Classes.Contains("nav")))
            other.Classes.Remove("selected");
        button.Classes.Add("selected");

        foreach (var (_, page) in NavPages)
            if (this.FindControl<Control>(page) is { } control)
                control.IsVisible = false;
        var selected = NavPages.FirstOrDefault(p => p.Tag == tag).Page;
        if (selected is not null && this.FindControl<Control>(selected) is { } target)
            target.IsVisible = true;
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void NetworkList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void OpenFindingFolder_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void OpenInvite_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void OpenSite_Click(object? sender, RoutedEventArgs e)
    {
        Process.Start(new ProcessStartInfo("https://requiersite.vercel.app") { UseShellExecute = true });
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void PickFile_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void PickFolder_Click(object? sender, RoutedEventArgs e)
    {
        if (this.FindControl<TextBlock>("ScanSubline") is { } line)
            line.Text = "Здесь нет защиты: это RequierUI, интерфейс без сканеров и реагирования.";
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void QuarantineFilter_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void QuarantineList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void QuarantineSearch_Changed(object? sender, TextChangedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void QuickFileScan_Click(object? sender, RoutedEventArgs e)
    {
        if (this.FindControl<TextBlock>("ScanSubline") is { } line)
            line.Text = "Здесь нет защиты: это RequierUI, интерфейс без сканеров и реагирования.";
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void QuickScan_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void RecheckNetworkBlock_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void RecheckShields_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void RefreshNetwork_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void RefreshQuarantine_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void ResetView_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void RestoreQuarantine_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void ResumeRansomProcesses_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void SignIn_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void SignOut_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void StageUpdate_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void StartHackCheck_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void StopFileScan_Click(object? sender, RoutedEventArgs e)
    {
        if (this.FindControl<TextBlock>("ScanSubline") is { } line)
            line.Text = "Здесь нет защиты: это RequierUI, интерфейс без сканеров и реагирования.";
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void Suggestion_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void SyncPlan_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void ToggleGardy_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void ToggleRansomMode_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void ToggleRansomware_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void UnblockSelected_Click(object? sender, RoutedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void UpdateList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
    }
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void Upgrade_Click(object? sender, RoutedEventArgs e)
    {
    }
}
