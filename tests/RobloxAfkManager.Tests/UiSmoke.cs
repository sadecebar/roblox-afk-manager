using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using RobloxAfkManager.App;
using RobloxAfkManager.App.ViewModels;
using RobloxAfkManager.Core;
using RobloxAfkManager.App.Controls;

namespace RobloxAfkManager.Tests;

internal static class UiSmoke
{
    public static void Run()
    {
        var application = Application.Current ?? new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        application.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("/RobloxAfkManager;component/Themes/Dark.xaml", UriKind.Relative) });
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());
        var listener = new BindingErrors();
        PresentationTraceSources.DataBindingSource.Listeners.Add(listener);
        PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Warning;
        var window = new MainWindow(new MainViewModel(accountNameLookup: new AccountNameTests.EmptyLookup(), clientNameStore: new MemoryClientNameStore(), workspaceStore: new MemoryWorkspaceStore()));
        var vm = (MainViewModel)window.DataContext;
        try
        {
            var refresh = vm.RefreshAsync();
            PumpUntil(() => refresh.IsCompleted, TimeSpan.FromSeconds(15));
            refresh.GetAwaiter().GetResult();
            Program.Check(!vm.Warning, vm.Message);
            Program.Check(vm.Monitors.Count > 0, "No monitors discovered by live read-only refresh");
            vm.Dispose();
            Directory.CreateDirectory("artifacts");
            byte[] pixels = new byte[48 * 48 * 4];
            for (int i = 0; i < pixels.Length; i += 4) { pixels[i] = 120; pixels[i + 1] = 90; pixels[i + 2] = 50; pixels[i + 3] = 255; }
            var avatarEncoder = new PngBitmapEncoder(); avatarEncoder.Frames.Add(BitmapFrame.Create(BitmapSource.Create(48, 48, 96, 96, PixelFormats.Bgra32, null, pixels, 48 * 4)));
            using var avatarStream = new MemoryStream(); avatarEncoder.Save(avatarStream); var fixtureAvatar = avatarStream.ToArray();
            foreach (var (count, ignored, width, height, name) in new[] {
                (9, 1, 1920, 1000, "eight-visible"), (12, 0, 1920, 1000, "twelve"),
                (12, 0, 1280, 720, "twelve-laptop"), (13, 1, 1024, 700, "twelve-ignored"),
                (16, 0, 1280, 720, "sixteen"),
                (24, 0, 1920, 1000, "twenty-four"), (32, 0, 1280, 720, "thirty-two"),
                (16, 0, 640, 360, "compact"), (64, 0, 1920, 1000, "sixty-four"),
                (9, 9, 920, 600, "all-ignored"), (0, 0, 920, 600, "empty"),
                (12, 0, 1920, 1000, "twelve-servers"), (12, 0, 1280, 720, "twelve-servers-laptop"), (16, 0, 640, 360, "compact-servers") })
            {
                var fake = new FakeWindowSystem(count);
                foreach (var id in fake.Bounds.Keys.ToArray()) fake.Bounds[id] = fake.Bounds[id] with { Width = 974, Height = 638 };
                // "-servers": two private servers are set and every account has a saved login, so the cards are grouped by server.
                string? root = name.Contains("-servers") ? Path.Combine(Path.GetTempPath(), "rafk-ui-" + Guid.NewGuid().ToString("N")) : null;
                RobloxAfkManager.Engine.LoginVault? vault = null;
                if (root is not null) { Directory.CreateDirectory(root); vault = new(Path.Combine(root, "logins.dat")); }
                using var preview = root is null ? new MainViewModel(fake, new TestLog())
                    : new MainViewModel(fake, new TestLog(), workspaceStore: new MemoryWorkspaceStore(), loginVault: vault, settingsFolder: root,
                        discordWebhook: new RobloxAfkManager.Engine.DiscordWebhook(root, new Program.FakeDiscord()), userIdle: new Program.FakeIdle());
                var ready = preview.RefreshAsync(); PumpUntil(() => ready.IsCompleted, TimeSpan.FromSeconds(5)); ready.GetAwaiter().GetResult();
                foreach (var client in preview.Clients.Take(ignored)) client.IsIgnored = true;
                window.DataContext = preview;
                if (count == 12) preview.SetClientName(preview.Clients[0], "FixtureAccountWithALongNameForLayoutTesting");
                foreach (var client in preview.Clients)
                    client.SetAccountDetails(new(new(1000 + client.ProcessId, 8, 18, SessionPhase.Joined,
                        DateTimeOffset.UtcNow.AddMinutes(-75), DateTimeOffset.UtcNow.AddMinutes(-75), DateTimeOffset.UtcNow),
                        "Fixture" + client.Slot, "Fixture game with a long title to check clipping", fixtureAvatar));
                if (vault is not null)
                {
                    foreach (var client in preview.Clients) vault.Save(client.AccountId!.Value, client.Label, new string('c', 130));
                    preview.PrivateServer1Link = "45418624af634644ad2617ba325e876f"; preview.PrivateServer2Link = "76b34ea6a6eb5d48a33a73d4efa6a7c6";
                    Program.Check(preview.IsGrouped, "two private servers are set but the dashboard is not grouped");
                    var headers = preview.DashboardItems.OfType<ServerGroupViewModel>().ToArray();
                    Program.Check(headers.Select(h => h.Key).SequenceEqual([1, 2]), "expected a group for each private server: " + string.Join(",", headers.Select(h => h.Key)));
                    Program.Check(headers[0].Count == "6/6" && headers[1].Count == $"{count - 6}/{count - 6}", $"server counts are wrong: {headers[0].Count}, {headers[1].Count}");
                }
                // At 640x360 the headings would squeeze the cards too much, so the dashboard drops them.
                Render(window, width, height, $"artifacts/dashboard-{name}.png", count - ignored, root is null || name.StartsWith("compact") ? 0 : 2);
                if (root is not null) try { Directory.Delete(root, true); } catch (IOException) { }
                if (count == 12)
                {
                    var fit = (RadioButton)window.FindName("FitModeButton");
                    var fill = (RadioButton)window.FindName("FillModeButton");
                    fit.SetCurrentValue(System.Windows.Controls.Primitives.ToggleButton.IsCheckedProperty, true); Pump();
                    Program.Check(preview.FitPreviews && !preview.FillPreviews && NativeSmoke.Descendants(window.Content as DependencyObject ?? window).OfType<LiveWindowPreview>().All(p => !p.FillPreview), "Fit control did not update every preview");
                    fill.SetCurrentValue(System.Windows.Controls.Primitives.ToggleButton.IsCheckedProperty, true); Pump();
                    Program.Check(preview.FillPreviews && !preview.FitPreviews && NativeSmoke.Descendants(window.Content as DependencyObject ?? window).OfType<LiveWindowPreview>().All(p => p.FillPreview), "Fill control did not update every preview");
                }
                if (count == 9 && ignored == 1)
                {
                    preview.UnignoreClientCommand.Execute(preview.IgnoredClients[0]);
                    Render(window, width, height, "artifacts/dashboard-nine.png", 9);
                    // Simulate new clients arriving without rebuilding the host window.
                    var id = new WindowIdentity(99, 999, 9999);
                    fake.Bounds[id] = new(0, 0, 974, 638); fake.Placements[id] = new(0, 1, 0, 0, 0, 0, fake.Bounds[id]);
                    ready = preview.RefreshAsync(); PumpUntil(() => ready.IsCompleted, TimeSpan.FromSeconds(5)); ready.GetAwaiter().GetResult();
                    Render(window, 920, 600, "artifacts/dashboard-added-client.png", 10);
                }
            }
            Program.Check(listener.Errors.Count == 0, string.Join(Environment.NewLine, listener.Errors));
            VerifyActivityPanel();
            VerifyOfflinePanel();
            VerifySettingsPanel();
        }
        finally
        {
            vm.Dispose(); window.Close();
            PresentationTraceSources.DataBindingSource.Listeners.Remove(listener);
        }
    }

    private static void Render(Window window, int width, int height, string path, int expectedTiles, int expectedHeaders = 0)
    {
        var root = (FrameworkElement)window.Content;
        root.Measure(new Size(width, height)); root.Arrange(new Rect(0, 0, width, height)); root.UpdateLayout();
        Pump();
        var dashboard = (ListBox)window.FindName("ClientDashboard");
        var items = NativeSmoke.Descendants(dashboard).OfType<ListBoxItem>().ToArray();
        var tiles = items.Where(i => i.DataContext is ClientTileViewModel).ToArray();
        var headers = items.Where(i => CompactDashboardPanel.GetIsGroupHeader(i) && i.RenderSize.Height > 0).ToArray(); // shown headings
        Program.Check(tiles.Length == expectedTiles, $"Expected {expectedTiles} visible tiles, got {tiles.Length}");
        Program.Check(headers.Length == expectedHeaders, $"Expected {expectedHeaders} server headings, got {headers.Length}");
        foreach (var header in headers)
        {
            var bounds = header.TransformToAncestor(dashboard).TransformBounds(new Rect(header.RenderSize));
            Program.Check(bounds.Height >= 20 && bounds.Top >= -1 && bounds.Bottom <= dashboard.ActualHeight + 1, $"A server heading is clipped: {bounds}");
            Program.Check(!header.Focusable, "A server heading can take keyboard focus");
            foreach (var tile in tiles)
                Program.Check(!tile.TransformToAncestor(dashboard).TransformBounds(new Rect(tile.RenderSize)).IntersectsWith(Rect.Inflate(bounds, -1, -1)), "A card overlaps a server heading");
        }
        Program.Check(!NativeSmoke.Descendants(dashboard).OfType<ScrollViewer>().Any(), "Dashboard must not scroll");
        var viewport = new Rect(0, 0, dashboard.ActualWidth, dashboard.ActualHeight);
        viewport.Inflate(1, 1); // Layout rounding at fractional logical pixels.
        foreach (var tile in tiles)
        {
            var bounds = tile.TransformToAncestor(dashboard).TransformBounds(new Rect(tile.RenderSize));
            Program.Check(viewport.Contains(bounds), $"Tile {bounds} is outside viewport {viewport}");
            var live = NativeSmoke.Descendants(tile).OfType<LiveWindowPreview>().Single();
            Program.Check(live.ActualWidth > 20 && live.ActualHeight > 10, "A preview disappeared at this density");
            Program.Check(Math.Abs(live.ActualWidth - (tile.ActualWidth - DashboardLayout.HorizontalChrome)) <= 1, "Preview inset differs from the compact card geometry");
            var ignore = NativeSmoke.Descendants(tile).OfType<CheckBox>().Single();
            // Dense cards show Ignore as an icon only, like Show and Restart.
            Program.Check(ignore.ActualWidth >= 20 && ignore.ActualHeight >= 16, "Ignore control is clipped"); // an icon, like Show and Restart
            var show = NativeSmoke.Descendants(tile).OfType<Button>().Single(b => b.Name == "ShowClientButton");
            var edit = NativeSmoke.Descendants(tile).OfType<Button>().Single(b => b.Name == "EditClientNameButton");
            Program.Check(show.ActualWidth >= 20, "Show control has no usable hit target");
            var tileBounds = new Rect(tile.RenderSize); tileBounds.Inflate(1, 1);
            foreach (var action in new FrameworkElement[] { show, ignore, edit })
            {
                var actionBounds = action.TransformToAncestor(tile).TransformBounds(new Rect(action.RenderSize));
                Program.Check(tileBounds.Contains(actionBounds), "A card action escapes its tile");
                var previewBounds = live.TransformToAncestor(tile).TransformBounds(new Rect(live.RenderSize));
                Program.Check(actionBounds.Top >= previewBounds.Bottom, "Preview overlaps a card action");
            }
        }
        if (tiles.Length > 0)
        {
            var bounds = tiles.Select(t => t.TransformToAncestor(dashboard).TransformBounds(new Rect(t.RenderSize))).ToArray();
            foreach (var row in bounds.GroupBy(b => Math.Round(b.Top)))
            {
                Program.Check(row.Min(b => b.Left) <= 1 && Math.Abs(row.Max(b => b.Right) - dashboard.ActualWidth) <= 2,
                    "Client row leaves unused space at the left or right of the viewport");
            }
            Program.Check(Math.Abs(bounds.Max(b => b.Bottom) - dashboard.ActualHeight) <= 2, "Client grid leaves unused space below the last row");
        }
        var shellBounds = new Rect(0, 0, width, height); shellBounds.Inflate(1, 1);
        var modes = (FrameworkElement)window.FindName("PreviewModes");
        Program.Check(shellBounds.Contains(modes.TransformToAncestor(root).TransformBounds(new Rect(modes.RenderSize))), "Preview mode selector is clipped");
        foreach (string control in new[] { "SettingsButton", "IgnoredButton", "RefreshButton", "RestoreWindowsButton", "ActivityButton" })
        {
            var button = (Button)window.FindName(control);
            Program.Check(shellBounds.Contains(button.TransformToAncestor(root).TransformBounds(new Rect(button.RenderSize))), $"{control} is clipped at {width}x{height}");
        }
        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(root);
        var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(path); encoder.Save(stream);
        Console.WriteLine($"Rendered manager UI only: {path}");
    }
    // A menu's picture including the room around it that holds its shadow (the surface's margin), so nothing is cut off.
    private static RenderTargetBitmap Snapshot(FrameworkElement surface)
    {
        var margin = surface.Margin;
        var bitmap = new RenderTargetBitmap((int)Math.Ceiling(surface.ActualWidth + margin.Left + margin.Right), (int)Math.Ceiling(surface.ActualHeight + margin.Top + margin.Bottom), 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(surface);
        return bitmap;
    }
    internal static void Pump()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() => frame.Continue = false));
        Dispatcher.PushFrame(frame);
    }
    private static void VerifyActivityPanel()
    {
        var store = new MemoryWorkspaceStore(); store.Write(new([], [new(DateTimeOffset.UtcNow, "Fixture account", "Window is no longer detected.", true)]));
        using var vm = new MainViewModel(new FakeWindowSystem(0), new TestLog(), workspaceStore: store);
        var host = new MainWindow(vm) { ShowActivated = false, WindowState = WindowState.Normal, Width = 900, Height = 600 };
        try
        {
            host.Show(); PumpUntil(() => !vm.Busy, TimeSpan.FromSeconds(5));
            ((Button)host.FindName("ActivityButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); Pump();
            var popup = (System.Windows.Controls.Primitives.Popup)host.FindName("ActivityPopup");
            Program.Check(popup.IsOpen && NativeSmoke.Descendants(popup.Child).OfType<TextBlock>().Any(t => t.Text == "Fixture account"), "Activity popup did not show stored history");
            var notifications = NativeSmoke.Descendants(popup.Child).OfType<CheckBox>().Single();
            notifications.IsChecked = false; Pump(); Program.Check(!store.Read().Notifications, "Notification preference did not save");
            NativeSmoke.Descendants(popup.Child).OfType<Button>().Single(b => NativeSmoke.Label(b) == "Clear").RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); Pump();
            Program.Check(!vm.HasActivity && store.Read().History.Count == 0, "Clear did not remove stored history");
            popup.IsOpen = false;
        }
        finally { host.Close(); Pump(); }
    }
    private static void VerifySettingsPanel()
    {
        using var vm = new MainViewModel(new FakeWindowSystem(2), new TestLog(), workspaceStore: new MemoryWorkspaceStore());
        var host = new MainWindow(vm) { ShowActivated = false, WindowState = WindowState.Normal, Width = 1100, Height = 760 };
        try
        {
            string settings = $"reopen={vm.AutoReopen} away={vm.AwayModeIndex}";
            host.Show(); PumpUntil(() => !vm.Busy, TimeSpan.FromSeconds(5));
            Program.Check($"reopen={vm.AutoReopen} away={vm.AwayModeIndex}" == settings, "showing the window changed an automation setting");
            ((Button)host.FindName("SettingsButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); Pump();
            var popup = (System.Windows.Controls.Primitives.Popup)host.FindName("SettingsPopup");
            Program.Check(popup.IsOpen, "Settings did not open");
            var tabs = new (string Tab, string Panel, Func<FrameworkElement, bool> Has)[]
            {
                ("SettingsTabAccounts", "SettingsAccountsPanel", p => NativeSmoke.Descendants(p).OfType<Button>().Any(b => NativeSmoke.Label(b) == "Log in to add an account…") && NativeSmoke.Descendants(p).OfType<Button>().Any(b => NativeSmoke.Label(b) == "Back up settings…")),
                ("SettingsTabAlerts", "SettingsAlertsPanel", p => NativeSmoke.Descendants(p).OfType<ComboBox>().Any() && NativeSmoke.Descendants(p).OfType<PasswordBox>().Any() && NativeSmoke.Descendants(p).OfType<Button>().Any(b => NativeSmoke.Label(b) == "Test")),
                ("SettingsTabLayout", "SettingsLayoutPanel", p => NativeSmoke.Descendants(p).OfType<Button>().Any(b => NativeSmoke.Label(b) == "Arrange now")),
                ("SettingsTabPlans", "SettingsPlansPanel", p => NativeSmoke.Descendants(p).OfType<ComboBox>().Any()),
            };
            Directory.CreateDirectory("artifacts");
            foreach (var (tab, panelName, has) in tabs)
            {
                ((RadioButton)host.FindName(tab)).IsChecked = true; Pump();
                for (var settle = DateTime.UtcNow.AddMilliseconds(450); DateTime.UtcNow < settle;) Pump(); // let the tab finish fading in
                foreach (var other in tabs)
                {
                    var panel = (FrameworkElement)host.FindName(other.Panel);
                    Program.Check((panel.Visibility == Visibility.Visible) == (other.Panel == panelName), $"{other.Panel} visibility is wrong while {tab} is selected");
                }
                Program.Check(has((FrameworkElement)host.FindName(panelName)), $"{panelName} is missing its controls");
                var surface = (FrameworkElement)popup.Child; surface.UpdateLayout();
                var bitmap = Snapshot(surface);
                var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
                using var stream = File.Create($"artifacts/settings-{panelName.Replace("Settings", "").Replace("Panel", "").ToLowerInvariant()}.png"); encoder.Save(stream);
            }
            popup.IsOpen = false;
            // The old header buttons are gone: everything lives in Settings now.
            Program.Check(host.FindName("ArrangeButton") is null && host.FindName("ResourceButton") is null && host.FindName("MobileButton") is null, "Old header tabs still exist");
            VerifyAutomationPanel(host, vm);
            VerifyResetMenu(host);
            VerifyHelp(host);
        }
        finally { host.Close(); Pump(); }
    }

    // The Automation menu replaces the six switches that used to sit in the header; it must change the same settings.
    private static void VerifyAutomationPanel(MainWindow host, MainViewModel vm)
    {
        string Settings() => $"reopen={vm.AutoReopen} teleport={vm.AutoRestartTeleport} away={vm.AwayModeIndex}";
        string settings = Settings();
        foreach (var gone in new[] { "AwayChip", "AlertsChip", "ReopenChip", "LoginFixChip", "QuietFixChip" })
            Program.Check(host.FindName(gone) is null, $"{gone} is still in the header");
        ((Button)host.FindName("AutomationButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); Pump();
        var popup = (System.Windows.Controls.Primitives.Popup)host.FindName("AutomationPopup");
        Program.Check(popup.IsOpen, "Automation did not open");
        for (var settle = DateTime.UtcNow.AddMilliseconds(500); DateTime.UtcNow < settle;) Pump();
        Program.Check(Settings() == settings, "opening the Automation menu changed a setting");
        popup.IsOpen = false; Pump();
        Program.Check(Settings() == settings, "closing the Automation menu changed a setting");
        popup.IsOpen = true; Pump();
        var surface = (FrameworkElement)popup.Child; surface.UpdateLayout();
        var switches = NativeSmoke.Descendants(surface).OfType<CheckBox>().ToArray();
        Program.Check(switches.Length == 2, "expected two automatic-fix switches, found " + switches.Length);
        Program.Check(vm.AutoRestartTeleport, "the teleport-failed restart should be on by default");
        bool reopen = vm.AutoReopen, teleport = vm.AutoRestartTeleport;
        foreach (var box in switches) box.IsChecked = !box.IsChecked; Pump();
        Program.Check(vm.AutoReopen != reopen && vm.AutoRestartTeleport != teleport, "a switch in the Automation menu did not change its setting");
        foreach (var box in switches) box.IsChecked = !box.IsChecked; Pump();
        var modes = NativeSmoke.Descendants(surface).OfType<RadioButton>().ToArray();
        Program.Check(modes.Length == 3, "expected three away modes");
        modes[1].IsChecked = true; Pump(); Program.Check(vm.SleepMode && vm.AwayLabel == "Sleep", "Sleep did not switch Sleep mode on");
        modes[2].IsChecked = true; Pump(); Program.Check(vm.AwayAtPc && !vm.SleepMode, "At PC was not chosen");
        modes[0].IsChecked = true; Pump(); Program.Check(vm.AwayAuto, "Automatic was not chosen");
        for (var settle = DateTime.UtcNow.AddMilliseconds(400); DateTime.UtcNow < settle;) Pump(); // let the menu finish fading in
        surface.UpdateLayout();
        var bitmap = Snapshot(surface);
        var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using (var stream = File.Create("artifacts/automation.png")) encoder.Save(stream);
        ((Button)host.FindName("AutomationAlertsButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); Pump();
        Program.Check(!popup.IsOpen && ((System.Windows.Controls.Primitives.Popup)host.FindName("SettingsPopup")).IsOpen && ((RadioButton)host.FindName("SettingsTabAlerts")).IsChecked == true,
            "Alert settings did not open Settings on the Alerts tab");
        ((System.Windows.Controls.Primitives.Popup)host.FindName("SettingsPopup")).IsOpen = false;
    }
    // Help explains the window to someone who never read the GitHub page, and links to the full guide.
    private static void VerifyHelp(MainWindow host)
    {
        ((Button)host.FindName("HelpButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); Pump();
        var popup = (System.Windows.Controls.Primitives.Popup)host.FindName("HelpPopup");
        Program.Check(popup.IsOpen, "Help did not open");
        for (var settle = DateTime.UtcNow.AddMilliseconds(400); DateTime.UtcNow < settle;) Pump();
        var surface = (FrameworkElement)popup.Child; surface.UpdateLayout();
        Program.Check(NativeSmoke.Descendants(surface).OfType<Button>().Any(b => NativeSmoke.Label(b) == "Open the full guide (GitHub)"), "Help has no link to the full guide");
        // The scroll area Help is wrapped in when it opens: render its whole content for the screenshot.
        var content = NativeSmoke.Descendants(surface).OfType<ScrollViewer>().FirstOrDefault()?.Content as FrameworkElement ?? surface;
        content.UpdateLayout();
        var bitmap = new RenderTargetBitmap((int)Math.Ceiling(content.ActualWidth), (int)Math.Ceiling(content.ActualHeight), 96, 96, PixelFormats.Pbgra32); bitmap.Render(content);
        var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using (var stream = File.Create("artifacts/help.png")) encoder.Save(stream);
        popup.IsOpen = false; Pump();
    }
    // Reset servers with two private servers: a menu with server 1, server 2 and both, each wired to the same command.
    private static void VerifyResetMenu(MainWindow host)
    {
        var popup = (System.Windows.Controls.Primitives.Popup)host.FindName("ResetPopup");
        popup.IsOpen = true; Pump();
        for (var settle = DateTime.UtcNow.AddMilliseconds(300); DateTime.UtcNow < settle;) Pump();
        var expected = new Dictionary<string, string> { ["ResetServer1Button"] = "1", ["ResetServer2Button"] = "2", ["ResetBothButton"] = "all", ["ResetPublicButton"] = "public" };
        foreach (var (name, parameter) in expected)
            Program.Check(host.FindName(name) is Button { Command: not null } button && Equals(button.CommandParameter, parameter), $"{name} is missing or not wired to Reset servers {parameter}");
        // The single-server buttons only show with two private servers; Both and Public always do.
        foreach (var name in new[] { "ResetBothButton", "ResetPublicButton" }) Program.Check(((Button)host.FindName(name)).ActualWidth > 0, $"{name} is not shown");
        var surface = (FrameworkElement)popup.Child; surface.UpdateLayout();
        var bitmap = Snapshot(surface);
        var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using (var stream = File.Create("artifacts/reset-servers.png")) encoder.Save(stream);
        popup.IsOpen = false; Pump();
    }
    private static void VerifyOfflinePanel()
    {
        var now = DateTimeOffset.UtcNow;
        var store = new MemoryWorkspaceStore();
        store.Write(new([new(501, null, 0, false, null, "FixtureNight", "Fixture game", now.AddMinutes(-14)),
            new(502, "Fixture alias", 1, false, null, "FixtureDawn", null, now.AddHours(-2)),
            new(503, null, 2, true, null, "FixtureIgnored", null, now.AddMinutes(-3))], []));
        using var vm = new MainViewModel(new FakeWindowSystem(0), new TestLog(), workspaceStore: store);
        var host = new MainWindow(vm) { ShowActivated = false, WindowState = WindowState.Normal, Width = 900, Height = 600 };
        try
        {
            host.Show(); PumpUntil(() => !vm.Busy, TimeSpan.FromSeconds(5));
            Program.Check(vm.OfflineCount == 2 && vm.HealthSummary == "2 offline", "Offline accounts were not counted");
            ((Button)host.FindName("OfflineButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); Pump();
            var popup = (System.Windows.Controls.Primitives.Popup)host.FindName("OfflinePopup");
            var texts = NativeSmoke.Descendants(popup.Child).OfType<TextBlock>().Select(t => t.Text).ToArray();
            Program.Check(popup.IsOpen && texts.Contains("FixtureNight") && texts.Contains("Fixture alias") && !texts.Contains("FixtureIgnored"), "Offline popup did not list the expected accounts");
            for (var settle = DateTime.UtcNow.AddMilliseconds(400); DateTime.UtcNow < settle;) Pump(); // let the panel finish fading in
            var panel = (FrameworkElement)popup.Child; panel.UpdateLayout();
            var bitmap = Snapshot(panel);
            var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using (var stream = File.Create("artifacts/offline-panel.png")) encoder.Save(stream);
            popup.IsOpen = false;
        }
        finally { host.Close(); Pump(); }
    }
    internal static void PumpUntil(Func<bool> condition, TimeSpan timeout)
    {
        var watch = Stopwatch.StartNew();
        while (!condition()) { if (watch.Elapsed > timeout) throw new TimeoutException("Desktop smoke test timed out"); Pump(); Thread.Sleep(25); }
    }
    private sealed class BindingErrors : TraceListener
    {
        public List<string> Errors { get; } = [];
        public override void Write(string? message) { if (!string.IsNullOrWhiteSpace(message)) Errors.Add(message); }
        public override void WriteLine(string? message) => Write(message);
    }
}
