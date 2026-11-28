using System.Windows;
using System.Windows.Controls;
using RobloxAfkManager.App.ViewModels;

namespace RobloxAfkManager.App.Controls;

// The dashboard list holds cards and, when grouped by server, a heading before each group; each gets its own container style.
public sealed class DashboardItemStyleSelector : StyleSelector
{
    public Style? CardStyle { get; set; }
    public Style? HeaderStyle { get; set; }
    public override Style? SelectStyle(object item, DependencyObject container) => item is ServerGroupViewModel ? HeaderStyle : CardStyle;
}
