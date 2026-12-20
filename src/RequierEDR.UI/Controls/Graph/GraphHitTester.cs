using Avalonia;

namespace RequierEDR_X.Controls.Graph;

public static class GraphHitTester
{
    private const double TouchSlop = 6;
    private const double MinHitRadius = 10;

    public static PlacedNode? HitTest(IReadOnlyList<PlacedNode> nodes, GraphViewport viewport, Point point)
    {
        PlacedNode? best = null;
        var bestDist = double.MaxValue;

        foreach (var node in nodes)
        {
            var screen = viewport.ToScreen(node.X, node.CenterY);
            var radius = ScreenRadius(node, viewport.Zoom);
            var hitRadius = Math.Max(MinHitRadius, radius + TouchSlop);
            var dx = screen.X - point.X;
            var dy = screen.Y - point.Y;
            var dist = dx * dx + dy * dy;
            if (dist <= hitRadius * hitRadius && dist < bestDist)
            {
                bestDist = dist;
                best = node;
            }
        }

        return best;
    }

    public static double ScreenRadius(PlacedNode node, double zoom)
    {
        var scale = Math.Clamp(Math.Sqrt(zoom), 0.6, 1.8);
        var baseRadius = node.Source.Children.Count > 0 ? 4 : 2.5;
        return baseRadius * scale;
    }
}
