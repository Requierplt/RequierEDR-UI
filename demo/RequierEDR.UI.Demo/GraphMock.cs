namespace RequierEDR.UI.Demo;

public static class GraphMock
{
    public static RequierEDR_X.ProcessNode Tree()
    {
        var system = Node("systemd", 1, 0);
        var sshd = Node("sshd", 812, 1);
        var bash = Node("bash", 2210, 812);
        var curl = Node("curl", 2244, 2210);
        var sh = Node("sh", 2245, 2244);
        var scan = Node("requieredr", 2300, 1);
        bash.Children.Add(curl);
        curl.Children.Add(sh);
        sshd.Children.Add(bash);
        system.Children.Add(sshd);
        system.Children.Add(scan);
        return system;
    }

    private static RequierEDR_X.ProcessNode Node(string name, int pid, int parentPid) => new()
    {
        Name = name,
        Pid = pid,
        ParentPid = parentPid,
        CreatedUtc = DateTime.UtcNow,
        CommandLine = $"/usr/bin/{name} --demo",
        ExePath = $"/usr/bin/{name}",
    };
}
