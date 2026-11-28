namespace RobloxAfkManager.App.ViewModels;

// The dashboard side of keeping accounts running. Reopening, login and quiet restarts, second-window cleanup and the Restart
// button live in the engine's HealthService; this turns them into properties and the Restart command.
public sealed partial class MainViewModel
{
    private HealthService keeper = null!;
    private bool recovering => keeper.Recovering;
    private bool reopening => keeper.Reopening;

    public bool AutoReopen
    {
        get => keeper.AutoReopen;
        set { if (keeper.AutoReopen == value) return; keeper.AutoReopen = value; Raise(); Raise(nameof(ShowAwayChip)); RaiseIndicators(); NoteSwitch("Automatic rejoin", value); }
    }
    // The Away indicator matters whenever something depends on it.
    public bool ShowAwayChip => webhook.Configured || keeper.AutoReopen;
    public TimeSpan ReopenAfter { get => keeper.ReopenAfter; set => keeper.ReopenAfter = value; }

    public bool AutoRestartTeleport { get => keeper.AutoRestartTeleport; set { if (keeper.AutoRestartTeleport == value) return; keeper.AutoRestartTeleport = value; Raise(); Raise(nameof(TeleportFixHint)); RaiseIndicators(); NoteSwitch("Teleport-failed restart", value); } }
    public string TeleportFixHint => keeper.AutoRestartTeleport ? "On: an account stuck on \"Teleport Failed\" (error 769) is restarted within about 30 seconds. Click to turn it off." : "Off: accounts stuck on \"Teleport Failed\" are left alone. Click to turn it on.";
    // Every change to an automatic fix is written to Activity, so it is clear afterwards when it was switched and what it did.
    private void NoteSwitch(string name, bool on, string detail = "") => AddActivity("Automation", $"{name} turned {(on ? "on" : "off")}.{detail}", false, announce: false, info: true);

    // The per-client Restart button: always allowed, no cooldown or hourly cap, because the person asked for it.
    public AsyncCommand RestartClientCommand { get; private set; } = null!;
    private bool CanRestart(object? parameter) => parameter is ClientTileViewModel tile && keeper.CanRestart(tile.Client);
    private Task RestartClientAsync(object? parameter) => parameter is ClientTileViewModel tile ? keeper.RestartAsync(tile.Client) : Task.CompletedTask;

    public void ToggleReopen()
    {
        if (!keeper.AutoReopen && !HasLaunchTarget) { Warning = true; Message = "Set a game first (Settings → Accounts → Game), then turn automatic rejoin on."; return; }
        if (!keeper.AutoReopen && vault.Logins.Count == 0) { Warning = true; Message = "Automatic rejoin needs a saved login. Add one in Settings → Accounts."; return; }
        AutoReopen = !keeper.AutoReopen;
    }
}
