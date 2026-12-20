using Avalonia.Media;

namespace RequierEDR_X.Controls.Graph;

public static class GraphTheme
{
    public static readonly IBrush Edge = Solid("#3C4750");
    public static readonly IBrush EdgeHi = Solid("#3DDC97");
    public static readonly IBrush Node = Solid("#A9B4BD");
    public static readonly IBrush NodeMatch = Solid("#FFB020");
    public static readonly IBrush NodeLeaf = Solid("#6E7A83");
    public static readonly IBrush Label = Solid("#C9E1EC");
    public static readonly IBrush LabelDim = Solid("#8A949C");
    public static readonly IBrush Hover = Solid("#D5DBE1");
    public static readonly IBrush Suspicious = Solid("#FF5D5D");
    public static readonly IBrush Interpreter = Solid("#FFB020");
    public static readonly IBrush ClusterFill = Solid("#16303D");

    public static readonly Typeface Face = new(FontFamily.Default);

    // Это проект RequierUI, здесь нет логики защиты и прочего.
    private static IBrush Solid(string hex) => new SolidColorBrush(Color.Parse(hex)).ToImmutable();
}
