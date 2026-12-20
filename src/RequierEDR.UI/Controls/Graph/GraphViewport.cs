using Avalonia;

namespace RequierEDR_X.Controls.Graph;

public readonly record struct GraphViewport(double Zoom, Vector Pan)
{
    public const double MinZoom = 0.15;
    public const double MaxZoom = 3.0;
    public static readonly GraphViewport Default = new(1.0, default);

    public Point ToScreen(double x, double y) => new(x * Zoom + Pan.X, y * Zoom + Pan.Y);

    public GraphViewport ZoomAt(Point cursor, double factor)
    {
        var newZoom = Math.Clamp(Zoom * factor, MinZoom, MaxZoom);
        if (Math.Abs(newZoom - Zoom) < 1e-6)
            return this;

        var ratio = newZoom / Zoom;
        var pan = new Vector(
            cursor.X - (cursor.X - Pan.X) * ratio,
            cursor.Y - (cursor.Y - Pan.Y) * ratio);
        return new GraphViewport(newZoom, pan);
    }

    public GraphViewport WithPan(Vector pan) => this with { Pan = pan };

    public GraphViewport ClampToContent(double graphWidth, double graphHeight, double viewWidth, double viewHeight, double padding = 24)
    {
        if (graphWidth <= 0 || graphHeight <= 0 || viewWidth <= 0 || viewHeight <= 0)
            return this;

        var x = ClampAxis(Pan.X, graphWidth * Zoom, viewWidth, padding);
        var y = ClampAxis(Pan.Y, graphHeight * Zoom, viewHeight, padding);
        return this with { Pan = new Vector(x, y) };

        static double ClampAxis(double pan, double scaled, double view, double padding)
        {
            var lo = Math.Min(padding, view - scaled - padding);
            var hi = Math.Max(padding, view - scaled - padding);
            return Math.Clamp(pan, lo, hi);
        }
    }

    public static GraphViewport Fit(
        double graphWidth, double graphHeight, double rootCenterY,
        double viewWidth, double viewHeight, double padding = 24)
    {
        if (graphWidth <= 0 || graphHeight <= 0 || viewWidth <= 0 || viewHeight <= 0)
            return Default;

        var zoomX = (viewWidth - padding * 2) / graphWidth;
        var zoomY = (viewHeight - padding * 2) / graphHeight;
        var zoom = Math.Clamp(Math.Min(zoomX, zoomY), MinZoom, MaxZoom);

        var pan = new Vector(
            (viewWidth - graphWidth * zoom) / 2,
            viewHeight / 2 - rootCenterY * zoom);

        return new GraphViewport(zoom, pan);
    }
}
