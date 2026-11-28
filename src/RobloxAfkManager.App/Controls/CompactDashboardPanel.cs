using System.Windows;
using System.Windows.Controls;
using RobloxAfkManager.Core;

namespace RobloxAfkManager.App.Controls;

// Packs aspect-aware tiles inside the viewport. There is deliberately no scrolling extent.
// Children marked IsGroupHeader start a group: the header gets a full-width strip and the cards after it fill rows of their own.
public sealed class CompactDashboardPanel : Panel
{
    public static readonly DependencyProperty PreviewAspectRatioProperty = DependencyProperty.Register(nameof(PreviewAspectRatio), typeof(double), typeof(CompactDashboardPanel),
        new FrameworkPropertyMetadata(1.5, FrameworkPropertyMetadataOptions.AffectsMeasure));
    public static readonly DependencyProperty GroupHeaderHeightProperty = DependencyProperty.Register(nameof(GroupHeaderHeight), typeof(double), typeof(CompactDashboardPanel),
        new FrameworkPropertyMetadata(30d, FrameworkPropertyMetadataOptions.AffectsMeasure));
    public static readonly DependencyProperty IsDenseProperty = DependencyProperty.RegisterAttached("IsDense", typeof(bool), typeof(CompactDashboardPanel),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));
    public static readonly DependencyProperty IsGroupHeaderProperty = DependencyProperty.RegisterAttached("IsGroupHeader", typeof(bool), typeof(CompactDashboardPanel),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsParentMeasure));
    public double PreviewAspectRatio { get => (double)GetValue(PreviewAspectRatioProperty); set => SetValue(PreviewAspectRatioProperty, value); }
    public double GroupHeaderHeight { get => (double)GetValue(GroupHeaderHeightProperty); set => SetValue(GroupHeaderHeightProperty, value); }
    public static bool GetIsDense(DependencyObject target) => (bool)target.GetValue(IsDenseProperty);
    public static void SetIsDense(DependencyObject target, bool value) => target.SetValue(IsDenseProperty, value);
    public static bool GetIsGroupHeader(DependencyObject target) => (bool)target.GetValue(IsGroupHeaderProperty);
    public static void SetIsGroupHeader(DependencyObject target, bool value) => target.SetValue(IsGroupHeaderProperty, value);

    protected override Size MeasureOverride(Size availableSize)
    {
        double width = double.IsFinite(availableSize.Width) ? availableSize.Width : 1200;
        double height = double.IsFinite(availableSize.Height) ? availableSize.Height : 700;
        foreach (var (child, rect, dense) in Place(width, height))
        {
            SetIsDense(child, dense);
            child.Measure(new Size(rect.Width, rect.Height));
        }
        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        foreach (var (child, rect, _) in Place(finalSize.Width, finalSize.Height)) child.Arrange(rect);
        return finalSize;
    }

    private IEnumerable<(UIElement Child, Rect Rect, bool Dense)> Place(double width, double height)
    {
        var children = InternalChildren.Cast<UIElement>().ToArray();
        var grouped = children.Any(GetIsGroupHeader) ? Grouped(children, width, height) : null;
        if (grouped is null)
        {
            // Not grouped, or too small for headings: one grid of cards, headings hidden.
            var cards = children.Where(c => !GetIsGroupHeader(c)).ToArray();
            var layout = DashboardLayout.Fit(cards.Length, width, height, PreviewAspectRatio);
            for (int i = 0; i < cards.Length; i++)
            {
                var cell = layout.Cell(i, cards.Length, width);
                yield return (cards[i], new Rect(cell.X, cell.Y, cell.Width, cell.Height), layout.IsDense);
            }
            foreach (var header in children.Where(GetIsGroupHeader)) yield return (header, new Rect(0, 0, 0, 0), layout.IsDense);
            yield break;
        }
        foreach (var item in grouped) yield return item;
    }

    // The cards under their group headings, or null when the headings would squeeze the cards below a usable size.
    private List<(UIElement Child, Rect Rect, bool Dense)>? Grouped(UIElement[] children, double width, double height)
    {
        // Which group each child is in, and its place within the group. Cards before the first header form a group of their own.
        var placed = new (int Group, int Index, bool Header)[children.Length];
        var sizes = new List<int>();
        for (int i = 0; i < children.Length; i++)
        {
            bool header = GetIsGroupHeader(children[i]);
            if (header || sizes.Count == 0) sizes.Add(0);
            int group = sizes.Count - 1;
            placed[i] = (group, header ? -1 : sizes[group]++, header);
        }
        var layout = GroupedDashboardLayout.Fit(sizes, width, height, PreviewAspectRatio, GroupHeaderHeight);
        if (!layout.FitsCards) return null;
        var result = new List<(UIElement, Rect, bool)>(children.Length);
        for (int i = 0; i < children.Length; i++)
        {
            var (group, index, header) = placed[i];
            var r = header ? layout.Header(group, width) : layout.Cell(group, index, width);
            result.Add((children[i], new Rect(r.X, r.Y, Math.Max(0, r.Width), Math.Max(0, r.Height)), layout.IsDense));
        }
        return result;
    }
}
