using System.Collections.ObjectModel;

namespace RobloxAfkManager.App.ViewModels;

// The heading above one group of cards: the accounts on one private server, on the public game, or not on a server plan.
public sealed class ServerGroupViewModel(int key) : ObservableObject
{
    private string count = "", detail = "", tone = "Idle", hint = "";

    // 1 or 2: a private server. 0: the public game. -1: clients with no saved login, or not identified yet.
    public int Key { get; } = key;
    public string Title => Key switch { 1 => "Private server 1", 2 => "Private server 2", 0 => "Public servers", _ => "Other clients" };
    public string Count { get => count; private set => Set(ref count, value); }
    public string Detail { get => detail; private set => Set(ref detail, value); }
    // Good: everyone here joined. Alert: someone needs a look. Idle: otherwise.
    public string Tone { get => tone; private set => Set(ref tone, value); }
    public string Hint { get => hint; private set => Set(ref hint, value); }

    internal void Update(int here, int? assigned, int joined, int attention)
    {
        Count = assigned is { } planned ? $"{here}/{planned}" : here.ToString();
        Detail = attention > 0 ? (attention == 1 ? "1 needs attention" : $"{attention} need attention") : joined == here ? "all joined" : $"{joined} joined";
        Tone = attention > 0 ? "Alert" : joined == here ? "Good" : "Idle";
        Hint = Key switch
        {
            1 or 2 => $"{here} account(s) on private server {Key}" + (assigned is { } a ? $"; {a} saved account(s) are assigned to it." : ".") +
                " An account is shown here once the manager sent it here, otherwise by its assigned server. Drag cards within a server to reorder them.",
            0 => $"{here} account(s) on the game's public servers: moved there with Reset servers → Public servers (they stay until you pick Both servers), or because their private servers were full.",
            _ => "Clients without a saved login (the manager does not start them, so they have no server), or whose account is not identified yet.",
        };
    }
}

// Groups the dashboard by private server when the person uses them: the cards stay in dashboard order inside each group.
public sealed partial class MainViewModel
{
    private readonly Dictionary<int, ServerGroupViewModel> groups = [];
    private static readonly int[] GroupOrder = [1, 2, 0, -1];

    // What the dashboard shows: the visible cards, with a heading before each server's cards when grouped.
    public ObservableCollection<object> DashboardItems { get; } = [];
    public bool IsGrouped { get; private set; }

    // The group a card is shown in, or null when the dashboard is not grouped.
    public int? GroupOf(ClientTileViewModel tile)
    {
        if (!IsGrouped) return null;
        int at = DashboardItems.IndexOf(tile);
        for (int i = at; i >= 0; i--) if (DashboardItems[i] is ServerGroupViewModel header) return header.Key;
        return null;
    }

    // Where an account is: 1 or 2 a private server, 0 the public game, null without a server plan.
    public int? ServerOf(long accountId) => launch.ServerOf(accountId);

    // The cards in the order they are shown (grouped order when grouped).
    public ClientTileViewModel[] ShownOrder => DashboardItems.OfType<ClientTileViewModel>().ToArray();

    private void RegroupDashboard()
    {
        if (disposed || launch is null) return; // launch is set during construction
        bool anyServer = launch.HasServer1 || launch.HasServer2;
        var preview = launch.HasServer1 && launch.HasServer2 ? launch.Assignments(commit: false) : null;
        var keyed = VisibleClients.Select(t => (Tile: t, Key: anyServer && t.AccountId is { } id ? launch.ServerOf(id, preview) ?? -1 : -1)).ToArray();
        // One private server and everybody on it: a heading would say nothing.
        bool grouped = anyServer && keyed.Length > 0 && (launch.HasServer1 && launch.HasServer2 || keyed.Select(k => k.Key).Distinct().Count() > 1);
        var desired = new List<object>();
        if (!grouped) desired.AddRange(VisibleClients);
        else
        {
            var assigned = launch.AssignedCounts(preview);
            foreach (int key in GroupOrder)
            {
                var members = keyed.Where(k => k.Key == key).Select(k => k.Tile).ToArray();
                if (members.Length == 0) continue;
                if (!groups.TryGetValue(key, out var header)) groups[key] = header = new(key);
                header.Update(members.Length, key is 1 or 2 ? assigned.GetValueOrDefault(key) : null,
                    members.Count(m => m.StatusTone == "Good"), members.Count(m => m.NeedsAttention));
                desired.Add(header); desired.AddRange(members);
            }
        }
        Reconcile(DashboardItems, desired);
        if (IsGrouped != grouped) { IsGrouped = grouped; Raise(nameof(IsGrouped)); }
    }

    // Swaps two cards when they are in the same group (cards cannot be dragged onto another server's group).
    public bool CanSwap(ClientTileViewModel first, ClientTileViewModel second) => GroupOf(first) == GroupOf(second);
}
