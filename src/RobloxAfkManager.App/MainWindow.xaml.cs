using System.Windows;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using RobloxAfkManager.App.Controls;
using RobloxAfkManager.App.ViewModels;

namespace RobloxAfkManager.App;
public partial class MainWindow : Window
{
    private readonly MainViewModel viewModel;
    private bool restoringResources;
    private Services.DesktopAlerts? desktopAlerts;
    public MainWindow() : this(new MainViewModel()) { }
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = this.viewModel = viewModel;
        viewModel.ConfirmReset = ConfirmResetServers;
        HelpVersionText.Text = $"Roblox AFK Manager {typeof(MainWindow).Assembly.GetName().Version?.ToString(3)}";
        viewModel.ResetChoiceRequested += OnResetChoiceRequested;
        SettingsPopup.Opened += (_, _) => AnimateIn(SettingsPopup);
        foreach (var popup in new[] { IgnoredPopup, NamePopup, ActivityPopup, OfflinePopup, HelpPopup })
        {
            popup.PopupAnimation = SystemParameters.ClientAreaAnimation ? PopupAnimation.Fade : PopupAnimation.None;
            popup.Opened += (_, _) =>
            {
                AnimateIn(popup);
                if (popup.Child is not Border border) return;
                double availableHeight = Math.Max(160, SystemParameters.WorkArea.Height - 80);
                if (border.Child is ScrollViewer existing) existing.MaxHeight = Math.Min(500, availableHeight);
                else
                {
                    var content = border.Child; border.Child = null;
                    border.Child = new ScrollViewer { Content = content, MaxHeight = Math.Min(500, availableHeight),
                        VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
                }
            };
        }
        Loaded += async (_, _) => await viewModel.RefreshAsync();
        viewModel.AlertRaised += OnAlert;
        Closed += (_, _) => { viewModel.AlertRaised -= OnAlert; viewModel.ResetChoiceRequested -= OnResetChoiceRequested; desktopAlerts?.Dispose(); viewModel.Dispose(); };
        PreviewKeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Escape && Panels.Any(p => p.IsOpen)) { foreach (var panel in Panels) panel.IsOpen = false; e.Handled = true; } };
    }
    // Panels ease in: a short fade and a few pixels of upward slide. Skipped when Windows animations are off.
    private static void AnimateIn(Popup popup)
    {
        if (!SystemParameters.ClientAreaAnimation || popup.Child is not FrameworkElement child) return;
        var shift = new System.Windows.Media.TranslateTransform(0, 10);
        child.RenderTransform = shift; child.Opacity = 0;
        var ease = new System.Windows.Media.Animation.CubicEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut };
        var fade = new System.Windows.Media.Animation.DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(170)) { EasingFunction = ease };
        fade.Completed += (_, _) => { child.BeginAnimation(UIElement.OpacityProperty, null); child.Opacity = 1; };
        child.BeginAnimation(UIElement.OpacityProperty, fade);
        shift.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, new System.Windows.Media.Animation.DoubleAnimation(10, 0, TimeSpan.FromMilliseconds(210)) { EasingFunction = ease });
    }
    // The toolbar is one row: below 1500 px the panel buttons show only icons, below 1100 px the actions do too.
    private void WorkspaceRoot_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        WorkspaceAppearance.SetIsCompact(WorkspaceRoot, e.NewSize.Width < 1100);
        WorkspaceAppearance.SetIsNarrow(WorkspaceRoot, e.NewSize.Width < 1500);
    }
    private Popup[] Panels => [IgnoredPopup, SettingsPopup, NamePopup, ActivityPopup, OfflinePopup, AutomationPopup, ResetPopup, HelpPopup];
    private void TogglePanel(Popup target)
    {
        bool open = !target.IsOpen;
        foreach (var panel in Panels) panel.IsOpen = false;
        target.IsOpen = open;
    }
    // Help: a short guide to every part of the window, and a link to the full guide on GitHub.
    public const string GuideAddress = "https://github.com/sadecebar/roblox-afk-manager#readme";
    private void HelpButton_Click(object sender, RoutedEventArgs e) => TogglePanel(HelpPopup);
    private void OpenGuide_Click(object sender, RoutedEventArgs e)
    {
        try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(GuideAddress) { UseShellExecute = true }); }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { viewModel.ShowMessage("Couldn't open the browser. The guide is at " + GuideAddress); }
    }
    // Welcome guide step 2: Settings → Accounts with the game field ready to paste into.
    private void ChooseGame_Click(object sender, RoutedEventArgs e)
    {
        OpenSettingsTab(SettingsTabAccounts);
        Dispatcher.BeginInvoke(() => GameLinkBox.Focus(), System.Windows.Threading.DispatcherPriority.Input);
    }
    private async void LoginNew_Click(object sender, RoutedEventArgs e) => await RunLoginAsync(null);
    private async void LoginRow_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: SavedLoginView row }) await RunLoginAsync(row.UserId, row.Name);
    }
    private async Task RunLoginAsync(long? userId, string? username = null)
    {
        OfflinePopup.IsOpen = false;
        var window = new LoginWindow(userId) { Owner = this };
        window.ShowDialog();
        if (window.Cookie is { } cookie && window.Login is { } login)
        {
            if (await viewModel.AddLoginAsync(cookie)) await LoginWindow.FinalizeFolderAsync(window.FolderPath, login.UserId);
        }
        else if (window.IsNewProfile) await LoginWindow.DiscardAsync(window.FolderPath); // closed without logging in
    }
    private void SaveDiscord_Click(object sender, RoutedEventArgs e)
    {
        string url = DiscordUrlBox.Password; DiscordUrlBox.Clear();
        viewModel.SaveDiscord(url, DiscordUserBox.Text);
    }
    private void SaveBoardChannel_Click(object sender, RoutedEventArgs e)
    {
        string url = BoardUrlBox.Password; BoardUrlBox.Clear();
        viewModel.SaveBoardChannel(url);
    }
    private void ClearBoardChannel_Click(object sender, RoutedEventArgs e) => viewModel.ClearBoardChannel();
    private void ClearDiscord_Click(object sender, RoutedEventArgs e) { DiscordUserBox.Clear(); viewModel.ClearDiscord(); }
    private bool ConfirmResetServers(int count, int? server) => server == 0
        ? MessageBox.Show(this, $"This closes the {count} running account(s) on private servers and opens them on the game's normal public servers, one every 20 seconds. Saved accounts that are not running open there too.\n\nThey stay on public servers through restarts and reopens until you choose Reset servers → Both servers.\n\nAre you sure?",
            "Move to public servers", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes
        : MessageBox.Show(this, server is { } n
        ? $"This closes the {count} running account(s) on private server {n}, even the healthy ones. The accounts on private server {3 - n} keep running.\n\nIt then waits 70 seconds after the last one has left so private server {n} empties and resets, and opens its accounts again, one at a time.\n\nClients that are ignored or have no saved login stay open, and a private server with someone still in it will not reset.\n\nAre you sure?"
        : $"This closes ALL {count} running account(s) that have a saved login, even the healthy ones.\n\nIt then waits 70 seconds after the last one has left so the private servers empty and reset, and opens every saved account again, one at a time.\n\nClients that are ignored or have no saved login stay open, and a private server with someone still in it will not reset.\n\nAre you sure?",
        server is { } s ? $"Reset private server {s}" : "Reset servers", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes;
    // Reset servers with two private servers: choose server 1, server 2 or both. Picking one closes the menu, then asks to confirm.
    private void OnResetChoiceRequested() => TogglePanel(ResetPopup);
    private void ResetChoice_Click(object sender, RoutedEventArgs e) => ResetPopup.IsOpen = false;
    private void Backup_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.SaveFileDialog { Title = "Back up manager settings", FileName = "RobloxAfkManager-settings.json", Filter = "Settings backup (*.json)|*.json" };
        if (dialog.ShowDialog(this) == true) viewModel.BackupSettings(dialog.FileName);
    }
    private void Restore_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog { Title = "Restore manager settings", Filter = "Settings backup (*.json)|*.json" };
        if (dialog.ShowDialog(this) == true) viewModel.RestoreSettings(dialog.FileName);
    }
    private async void AddLogin_Click(object sender, RoutedEventArgs e)
    {
        string cookie = CookieBox.Password; CookieBox.Clear();
        await viewModel.AddLoginAsync(cookie);
    }
    private void AutomationButton_Click(object sender, RoutedEventArgs e) => TogglePanel(AutomationPopup);
    private void AutomationAlerts_Click(object sender, RoutedEventArgs e) => OpenSettingsTab(SettingsTabAlerts);
    private void OpenSettingsTab(RadioButton tab)
    {
        tab.IsChecked = true;
        if (!SettingsPopup.IsOpen) TogglePanel(SettingsPopup);
    }
    private void SettingsButton_Click(object sender, RoutedEventArgs e) => TogglePanel(SettingsPopup);
    private void ClearMain_Click(object sender, RoutedEventArgs e) => viewModel.MainClient = null;
    private void ArrangeNow_Click(object sender, RoutedEventArgs e) => SettingsPopup.IsOpen = false;
    private void IgnoredButton_Click(object sender, RoutedEventArgs e) => TogglePanel(IgnoredPopup);
    private void ActivityButton_Click(object sender, RoutedEventArgs e) { TogglePanel(ActivityPopup); if (ActivityPopup.IsOpen) viewModel.MarkActivityRead(); }
    private void OfflineButton_Click(object sender, RoutedEventArgs e) => TogglePanel(OfflinePopup);
    private void CopyOfflineName_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: OfflineAccountView account }) return;
        try { Clipboard.SetText(account.Name); viewModel.ReportCopied(account.Name); }
        catch (COMException) { /* Clipboard busy: the name stays visible in the list. */ }
    }
    private void ClearActivity_Click(object sender, RoutedEventArgs e) => viewModel.ClearActivity();
    private void OnAlert(Core.ActivityEntry entry) => desktopAlerts?.Show(entry);
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var handle = new WindowInteropHelper(this).Handle;
        desktopAlerts = new(handle);
        // The title bar takes the theme's canvas colour.
        var canvas = (TryFindResource("CanvasBrush") as System.Windows.Media.SolidColorBrush)?.Color ?? System.Windows.Media.Color.FromRgb(0x07, 0x07, 0x0A);
        WindowChrome.UseDarkTitleBar(handle, canvas.R, canvas.G, canvas.B);
        HwndSource.FromHwnd(handle)?.AddHook(WindowMessage);
    }
    private nint WindowMessage(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        if (msg is 0x7E or 0x1A or 0x2E0) viewModel.NotifyDisplayChanged();
        return 0;
    }
    protected override async void OnClosing(CancelEventArgs e)
    {
        if (viewModel.Busy || restoringResources) { e.Cancel = true; return; }
        if (viewModel.HasResourceChanges)
        {
            e.Cancel = true; restoringResources = true;
            try { if (await viewModel.StopResourcePlansAsync(forgetPreferences: false)) { restoringResources = false; Close(); } }
            finally { restoringResources = false; }
            return;
        }
        base.OnClosing(e);
    }
}
