namespace RobloxAfkManager.Core;

// Dashboard geometry is in WPF logical units, completely separate from game-window geometry.
public readonly record struct DashboardLayout(int Columns, int Rows, double TileWidth, double TileHeight, double Gap)
{
    public const double HorizontalChrome = 10;
    public const double VerticalChrome = 113; // identity, one status line and the actions (CPU/RAM moved into the status line's tooltip)
    public const double DenseHorizontalChrome = 10;
    public const double DenseVerticalChrome = 54;

    public bool IsDense => TileWidth < 240 || TileHeight < 240;

    // Expand a partially occupied last row too; no empty strip remains on its right.
    public (double X, double Y, double Width, double Height) Cell(int index, int count, double width)
    {
        int row = index / Columns;
        int rowCount = Math.Min(Columns, count - row * Columns);
        double cellWidth = Math.Max(0, (width - (rowCount - 1) * Gap) / rowCount);
        return ((index % Columns) * (cellWidth + Gap), row * (TileHeight + Gap), cellWidth, TileHeight);
    }

    public static DashboardLayout Fit(int count, double width, double height, double aspectRatio) =>
        count <= 0 ? new(1, 1, 0, 0, 0) : Fit([count], width, height, aspectRatio);

    // Groups share one column count and tile size; each group starts on a new row, so its rows are counted separately.
    // `height` is what is left for tiles after the group headers.
    internal static DashboardLayout Fit(IReadOnlyList<int> groups, double width, double height, double aspectRatio)
    {
        int largest = groups.Count == 0 ? 0 : groups.Max();
        if (largest <= 0 || !double.IsFinite(width) || !double.IsFinite(height) || width <= 0 || height <= 0)
            return new(1, 1, 0, 0, 0);
        double aspect = double.IsFinite(aspectRatio) ? Math.Clamp(aspectRatio, 0.5, 3) : 1.5;
        var best = new DashboardLayout(1, groups.Sum(), 0, 0, 0);
        double bestPreview = -1;
        for (int columns = 1; columns <= largest; columns++)
        {
            int rows = groups.Sum(n => (n + columns - 1) / columns);
            double gap = Math.Min(10, Math.Min(width / (columns * 2), height / (rows * 2)));
            double cellWidth = (width - (columns - 1) * gap) / columns;
            double cellHeight = (height - (rows - 1) * gap) / rows;
            // Preserve the compact controls whenever a wider layout already has a usable preview.
            if (cellWidth < 90 && bestPreview > 0) continue;
            bool dense = cellWidth < 240 || cellHeight < 240;
            double chromeWidth = dense ? DenseHorizontalChrome : HorizontalChrome;
            double chromeHeight = dense ? DenseVerticalChrome : VerticalChrome;
            double previewWidth = Math.Max(0,
                Math.Min(cellWidth - chromeWidth, (cellHeight - chromeHeight) * aspect));
            // Avoid narrow columns that cannot hold the compact Show/Ignore controls.
            previewWidth *= Math.Pow(Math.Min(1, cellWidth / 120), 2);
            // Prefer wider cards when image sizes are within eight percent; dense
            // chrome is a fallback for small viewports, not a reward for crowding.
            double tolerance = Math.Max(0.01, bestPreview * 0.08);
            bool tied = Math.Abs(previewWidth - bestPreview) <= tolerance;
            if (previewWidth > bestPreview + tolerance || tied && columns < best.Columns)
            {
                bestPreview = previewWidth;
                // Aspect ratio selects the grid; it must not shrink the grid's occupied area.
                best = new(columns, rows, cellWidth, cellHeight, gap);
            }
        }
        return best;
    }
}

// The dashboard split into labelled groups (one per private server): a header strip above each group, then its cards. Every group
// uses the same columns and card size, and a group's partly filled last row is stretched like the ungrouped grid's.
public sealed class GroupedDashboardLayout
{
    private readonly int[] sizes;
    private readonly double[] tops;

    public DashboardLayout Grid { get; }
    public double HeaderHeight { get; }
    public bool IsDense => Grid.IsDense;
    // Room left for a card's controls and a preview. When the headings would take that away, the dashboard is better without them.
    public bool FitsCards => Grid.TileWidth >= 90 && Grid.TileHeight >= DashboardLayout.DenseVerticalChrome + 24;

    private GroupedDashboardLayout(int[] sizes, DashboardLayout grid, double headerHeight)
    {
        this.sizes = sizes; Grid = grid; HeaderHeight = headerHeight;
        tops = new double[sizes.Length];
        double y = 0;
        for (int g = 0; g < sizes.Length; g++)
        {
            tops[g] = y;
            int rows = (sizes[g] + grid.Columns - 1) / grid.Columns;
            y += headerHeight + rows * (grid.TileHeight + grid.Gap);
        }
    }

    public static GroupedDashboardLayout Fit(IReadOnlyList<int> sizes, double width, double height, double aspectRatio, double headerHeight)
    {
        var groups = sizes.ToArray();
        // The gap after a group's last row separates it from the next header, so the last group's trailing gap is given back.
        double forTiles = height - groups.Length * headerHeight;
        var grid = DashboardLayout.Fit(groups, width, Math.Max(1, forTiles), aspectRatio);
        return new(groups, grid, headerHeight);
    }

    public (double X, double Y, double Width, double Height) Header(int group, double width) => (0, tops[group], width, HeaderHeight);

    public (double X, double Y, double Width, double Height) Cell(int group, int index, double width)
    {
        var (x, y, w, h) = Grid.Cell(index, sizes[group], width);
        return (x, tops[group] + HeaderHeight + y, w, h);
    }
}
