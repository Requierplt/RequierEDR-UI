namespace RequierEDR_X.Controls.Graph;

public sealed record PlacedNode(ProcessNode Source, int Depth, double X, double CenterY);

public sealed record GraphLayoutResult(
    IReadOnlyList<PlacedNode> Nodes,
    IReadOnlyDictionary<int, PlacedNode> ByPid,
    double Width,
    double Height,
    double RootCenterY);

public static class GraphLayout
{
    public const double LayerWidth = 220;
    public const double RowHeight = 26;
    private const double NodeRightPadding = 170;
    private const int MaxDepth = 512;

    public static GraphLayoutResult Compute(IReadOnlyList<ProcessNode> roots)
    {
        var nodes = new List<PlacedNode>(capacity: Math.Max(roots.Count * 4, 64));
        var byPid = new Dictionary<int, PlacedNode>(capacity: roots.Count * 4);
        var visited = new HashSet<int>(roots.Count * 4);
        var rootCenters = new List<double>(roots.Count);

        double leafY = 0;
        foreach (var root in roots)
        {
            if (!visited.Add(root.Pid))
                continue;
            rootCenters.Add(Place(root, 0, ref leafY, nodes, byPid, visited));
        }

        var width = nodes.Count > 0 ? nodes.Max(n => n.X) + NodeRightPadding : 0;
        return new GraphLayoutResult(
            nodes,
            byPid,
            width,
            Math.Max(leafY + RowHeight, 60),
            rootCenters.Count > 0 ? rootCenters.Average() : 0);
    }

    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private static double Place(
        ProcessNode node,
        int depth,
        ref double leafY,
        List<PlacedNode> nodes,
        Dictionary<int, PlacedNode> byPid,
        HashSet<int> visited)
    {
        double centerY;

        if (node.Children.Count == 0 || depth >= MaxDepth)
        {
            centerY = leafY + RowHeight / 2;
            leafY += RowHeight;
        }
        else
        {
            double sum = 0;
            var count = 0;
            foreach (var child in node.Children)
            {
                if (!visited.Add(child.Pid))
                    continue;
                sum += Place(child, depth + 1, ref leafY, nodes, byPid, visited);
                count++;
            }

            if (count == 0)
            {
                centerY = leafY + RowHeight / 2;
                leafY += RowHeight;
            }
            else
            {
                centerY = sum / count;
            }
        }

        var placed = new PlacedNode(node, depth, depth * LayerWidth + 16, centerY);
        nodes.Add(placed);
        byPid[node.Pid] = placed;
        return centerY;
    }
}
