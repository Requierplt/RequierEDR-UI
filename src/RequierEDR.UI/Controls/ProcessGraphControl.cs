using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Rendering;
using Avalonia.Threading;
using RequierEDR_X.Controls.Graph;

namespace RequierEDR_X.Controls;

public sealed class NodeSelectedEventArgs(ProcessNode node, KeyModifiers modifiers) : EventArgs
{
    public ProcessNode Node { get; } = node;
    public KeyModifiers Modifiers { get; } = modifiers;
}

public sealed class ProcessGraphControl : Control, ICustomHitTest
{
    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private readonly Dictionary<(int Pid, int SizeKey, bool Match, bool Selected, bool Hover), FormattedText> _textCache = new();
    private readonly Dictionary<int, int> _parentOf = new();
    private readonly DispatcherTimer _pulseTimer = new() { Interval = TimeSpan.FromMilliseconds(250) };

    private GraphLayoutResult _layout = new(
        Array.Empty<PlacedNode>(),
        new Dictionary<int, PlacedNode>(),
        0, 0, 0);
    private GraphViewport _viewport = GraphViewport.Default;
    private int _selectedPid = -1;
    private int _hoverPid = -1;
    private string _query = "";

    private bool _fitPending = true;
    private bool _dragging;
    private Point _dragStart;
    private Vector _panStart;
    private bool _moved;
    private bool _hasSuspicious;
    private double _pulsePhase;

    private static readonly Cursor DragCursor = new(StandardCursorType.SizeAll);
    private static readonly Cursor HandCursor = new(StandardCursorType.Hand);

    public event EventHandler<NodeSelectedEventArgs>? NodeSelected;
    public event EventHandler? SelectionCleared;

    public ProcessGraphControl()
    {
        ClipToBounds = true;
        Focusable = true;
        _pulseTimer.Tick += (s, e) =>
        {
            _pulsePhase += 0.5;
            if (_hasSuspicious)
                InvalidateVisual();
        };
    }

    public bool HitTest(Point point) => new Rect(Bounds.Size).Contains(point);

    public void SetGraph(IReadOnlyList<ProcessNode> roots, string query, bool preserveView = false)
    {
        _query = query.Trim();
        _layout = GraphLayout.Compute(roots);
        _textCache.Clear();
        _parentOf.Clear();
        foreach (var placed in _layout.Nodes)
            foreach (var child in placed.Source.Children)
                _parentOf[child.Pid] = placed.Source.Pid;

        _hasSuspicious = _layout.Nodes.Any(n => IsSuspicious(n.Source));
        if (_hasSuspicious && !_pulseTimer.IsEnabled)
            _pulseTimer.Start();
        else if (!_hasSuspicious && _pulseTimer.IsEnabled)
            _pulseTimer.Stop();

        if (!preserveView)
            _fitPending = true;

        if (!_layout.ByPid.ContainsKey(_selectedPid))
            _selectedPid = -1;
        if (!_layout.ByPid.ContainsKey(_hoverPid))
            _hoverPid = -1;

        InvalidateVisual();
    }

    public void ResetView()
    {
        _fitPending = true;
        InvalidateVisual();
    }

    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private bool IsSuspicious(ProcessNode node)
    {
        if (node.IsCluster)
            return false;
        if (node.HasDeletedBinary)
            return true;
        return _query.Length == 0 && node.ParentPid > 2 && !_parentOf.ContainsKey(node.Pid)
               && !_layout.ByPid.ContainsKey(node.ParentPid);
    }

    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private bool IsInterpreterRelated(ProcessNode node)
    {
        if (node.IsInterpreter)
            return true;
        return _parentOf.TryGetValue(node.Pid, out var parentPid)
               && _layout.ByPid.TryGetValue(parentPid, out var parent)
               && parent.Source.IsInterpreter;
    }

    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private HashSet<int> ComputeHighlight()
    {
        var set = new HashSet<int>();
        var pid = _selectedPid >= 0 ? _selectedPid : _hoverPid;
        if (pid < 0)
            return set;

        var cur = pid;
        for (var i = 0; i < 512; i++)
        {
            set.Add(cur);
            if (!_parentOf.TryGetValue(cur, out var parent))
                break;
            cur = parent;
        }

        if (_layout.ByPid.TryGetValue(pid, out var placed))
            AddDescendants(placed.Source, set, 0);
        return set;
    }

    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private static void AddDescendants(ProcessNode node, HashSet<int> set, int depth)
    {
        if (depth > 128)
            return;
        foreach (var child in node.Children)
        {
            set.Add(child.Pid);
            AddDescendants(child, set, depth + 1);
        }
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        if (_fitPending && Bounds.Width > 0 && Bounds.Height > 0)
        {
            _viewport = GraphViewport.Fit(
                    _layout.Width, _layout.Height, _layout.RootCenterY,
                    Bounds.Width, Bounds.Height)
                .ClampToContent(_layout.Width, _layout.Height, Bounds.Width, Bounds.Height);
            _fitPending = false;
        }

        if (_layout.Nodes.Count == 0)
            return;

        var view = new Rect(-64, -64, Bounds.Width + 128, Bounds.Height + 128);
        var highlight = ComputeHighlight();
        if (highlight.Count > 0)
        {
            using (context.PushOpacity(0.15))
                DrawGraph(context, view, highlight, dimmed: true);
            DrawGraph(context, view, highlight, dimmed: false);
        }
        else
        {
            DrawGraph(context, view, highlight, dimmed: false);
        }
    }

    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private void DrawGraph(DrawingContext context, Rect view, HashSet<int> highlight, bool dimmed)
    {
        var dimActive = highlight.Count > 0;
        var edgePen = new Pen(GraphTheme.Edge, 1);
        var hiPen = new Pen(GraphTheme.EdgeHi, 1.6);
        var labelSize = Math.Clamp(10 * _viewport.Zoom, 7, 15);
        var sizeKey = (int)Math.Round(labelSize * 2);
        var pulse = 1 + 0.3 * (0.5 + 0.5 * Math.Sin(_pulsePhase));

        bool IsDimTarget(int pid) => dimActive && !highlight.Contains(pid);

        foreach (var placed in _layout.Nodes)
        {
            foreach (var child in placed.Source.Children)
            {
                if (!_layout.ByPid.TryGetValue(child.Pid, out var childPlaced))
                    continue;
                var a = _viewport.ToScreen(placed.X, placed.CenterY);
                var b = _viewport.ToScreen(childPlaced.X, childPlaced.CenterY);
                if (!BoundingBoxIntersects(a, b, view))
                    continue;
                if (dimmed != (IsDimTarget(placed.Source.Pid) && IsDimTarget(child.Pid)))
                    continue;
                var highlighted = dimActive && (!IsDimTarget(placed.Source.Pid) || !IsDimTarget(child.Pid));
                context.DrawLine(highlighted ? hiPen : edgePen, a, b);
            }
        }

        foreach (var placed in _layout.Nodes)
        {
            var node = placed.Source;
            var center = _viewport.ToScreen(placed.X, placed.CenterY);
            var labelWidth = 200 * Math.Max(_viewport.Zoom, 0.6);
            if (!view.Intersects(new Rect(center.X - 10, center.Y - 14, labelWidth + 22, 28)))
                continue;
            if (dimmed != IsDimTarget(node.Pid))
                continue;

            var match = Matches(node);
            var selected = node.Pid == _selectedPid;
            var hover = node.Pid == _hoverPid;
            var suspicious = IsSuspicious(node);
            var amber = IsInterpreterRelated(node);
            var hasChildren = node.Children.Count > 0;

            var scale = Math.Clamp(Math.Sqrt(_viewport.Zoom), 0.6, 1.8);
            if (node.IsCluster)
            {
                var label = GetFormatted(node, labelSize, sizeKey, match, selected, hover);
                var width = Math.Min((label.Width > 0 ? label.Width : 120) + 20, 220);
                var rect = new Rect(center.X - 4, center.Y - 9, width, 18);
                context.DrawRectangle(GraphTheme.ClusterFill, new Pen(GraphTheme.Node, 1), new RoundedRect(rect, 9));
                context.DrawText(label, new Point(center.X + 6, center.Y - labelSize / 2 - 1));
                continue;
            }

            var brush = suspicious ? GraphTheme.Suspicious
                : selected ? GraphTheme.EdgeHi
                : match ? GraphTheme.NodeMatch
                : hover ? GraphTheme.Hover
                : hasChildren ? GraphTheme.Node
                : GraphTheme.NodeLeaf;

            var radius = GraphHitTester.ScreenRadius(placed, _viewport.Zoom) * (suspicious ? pulse : 1);
            var ring = amber ? new Pen(GraphTheme.Interpreter, 1.4) : null;
            context.DrawEllipse(brush, ring, center, radius, radius);

            if (!ShouldDrawLabel(node, selected, match, hasChildren) || dimmed)
                continue;
            var text = GetFormatted(node, labelSize, sizeKey, match, selected, hover);
            context.DrawText(text, new Point(center.X + radius + 4, center.Y - labelSize / 2 - 1));
        }
    }

    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private bool ShouldDrawLabel(ProcessNode node, bool selected, bool match, bool hasChildren)
    {
        if (node.IsCluster || selected || match)
            return true;
        if (hasChildren)
            return _viewport.Zoom >= 0.35;
        return _viewport.Zoom >= 0.9;
    }

    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private bool Matches(ProcessNode node)
    {
        if (_query.Length == 0) return false;
        if (node.Name.Contains(_query, StringComparison.OrdinalIgnoreCase)) return true;
        if (node.CommandLine?.Contains(_query, StringComparison.OrdinalIgnoreCase) == true) return true;
        return _query.All(char.IsDigit) && node.Pid.ToString() == _query;
    }

    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private FormattedText GetFormatted(ProcessNode node, double labelSize, int sizeKey, bool match, bool selected, bool hover)
    {
        var key = (node.Pid, sizeKey, match, selected, hover);
        if (_textCache.TryGetValue(key, out var cached))
            return cached;
        if (_textCache.Count > 4000)
            _textCache.Clear();

        var brush = selected ? GraphTheme.EdgeHi
            : match ? GraphTheme.NodeMatch
            : hover ? GraphTheme.Hover
            : GraphTheme.Label;
        var text = new FormattedText(
            node.Name,
            System.Globalization.CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            GraphTheme.Face,
            labelSize,
            brush)
        {
            MaxTextWidth = 200 * Math.Max(_viewport.Zoom, 0.6),
            MaxTextHeight = labelSize * 2 + 4,
            Trimming = TextTrimming.CharacterEllipsis
        };
        _textCache[key] = text;
        return text;
    }

    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private static bool BoundingBoxIntersects(Point a, Point b, Rect r)
    {
        var minX = Math.Min(a.X, b.X);
        var maxX = Math.Max(a.X, b.X);
        var minY = Math.Min(a.Y, b.Y);
        var maxY = Math.Max(a.Y, b.Y);
        return maxX >= r.X && minX <= r.Right && maxY >= r.Y && minY <= r.Bottom;
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        var factor = e.Delta.Y > 0 ? 1.15 : 1 / 1.15;
        var next = _viewport.ZoomAt(e.GetPosition(this), factor)
            .ClampToContent(_layout.Width, _layout.Height, Bounds.Width, Bounds.Height);
        if (next == _viewport)
            return;
        _viewport = next;
        InvalidateVisual();
        e.Handled = true;
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        Focus();
        _dragging = true;
        _moved = false;
        _dragStart = e.GetPosition(this);
        _panStart = _viewport.Pan;
        Cursor = DragCursor;
        e.Pointer.Capture(this);
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        var pos = e.GetPosition(this);

        if (_dragging)
        {
            var delta = pos - _dragStart;
            if (!_moved && (Math.Abs(delta.X) > 3 || Math.Abs(delta.Y) > 3))
                _moved = true;
            if (_moved)
            {
                _viewport = _viewport.WithPan(_panStart + (Vector)delta)
                    .ClampToContent(_layout.Width, _layout.Height, Bounds.Width, Bounds.Height);
                InvalidateVisual();
            }
            e.Handled = true;
            return;
        }

        var hit = GraphHitTester.HitTest(_layout.Nodes, _viewport, pos);
        var newHover = hit?.Source.Pid ?? -1;
        if (newHover != _hoverPid)
        {
            _hoverPid = newHover;
            Cursor = newHover >= 0 ? HandCursor : Cursor.Default;
            InvalidateVisual();
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (!_dragging)
            return;

        _dragging = false;
        Cursor = Cursor.Default;
        e.Pointer.Capture(null);

        if (_moved)
        {
            e.Handled = true;
            return;
        }

        var hit = GraphHitTester.HitTest(_layout.Nodes, _viewport, e.GetPosition(this));
        if (hit is null)
        {
            if (_selectedPid >= 0)
            {
                _selectedPid = -1;
                InvalidateVisual();
                SelectionCleared?.Invoke(this, EventArgs.Empty);
            }
        }
        else
        {
            _selectedPid = hit.Source.Pid;
            InvalidateVisual();
            NodeSelected?.Invoke(this, new NodeSelectedEventArgs(hit.Source, e.KeyModifiers));
        }
        e.Handled = true;
    }
}
