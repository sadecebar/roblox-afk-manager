# Changelog

## v1.0.0: First release

Released 2026-11-29. The first release meant for everyone: a new look, a welcome guide and built-in Help so the app explains itself, previews that show only the game, Teleport Failed fixed automatically, and resets for one private server at a time or a move to public servers. Versions before 1.0.0 were test versions (pre-releases).

### Made for new users
- **Welcome guide.** With no Roblox running, the dashboard shows three steps (add your accounts, choose the game, open them), each with its own button and a green tick once it's done.
- **Help inside the app.** The **?** button in the top bar explains every part of the window in plain words, with a link to the full guide on GitHub.
- **Settings → Accounts is in order.** Your accounts first (with **Log in to add an account…** right there), then the game and private servers with instructions for copying their links, then opening them, then backup. Adding an account by cookie moved under Advanced. The rejoin and Teleport Failed switches live only in the Automation menu now, and Reset servers only in the top bar.
- **Clearer texts** in the Alerts tab and the Away modes, and a README written for people who just downloaded the app.

### New look
- **A darker, simpler design, styled after Apple's apps.** Neutral graphite instead of violet, one blue accent, rounded cards, and soft shadows on menus, which fade in when they open. Switches look and move like iOS switches, and Fill/Fit, the away modes and the Settings tabs are segmented controls.
- **More room for the clients.** The header is one toolbar row, and fleet health, joined count and total RAM moved to the status bar at the bottom. Each card's controls are one row under the preview instead of three (about 57 instead of 113 pixels): avatar, name with status and RAM, and icon buttons for Show, Restart and Ignore (their names are in the tooltips). The game name moved into the preview's tooltip and the slot number onto the preview's corner. Below 1500 pixels wide the panel buttons show only icons, and below 1100 the actions do too.
- **Previews show only the gameplay.** The client's window frame, its white "Roblox" title bar and Roblox's own top bar (the Roblox button, menu and chat icons) are cropped away, in Fill and in Fit. A window too small to lose the top bar keeps it. The game windows themselves are not changed.
- **Live numbers in a monospaced face**, so RAM, counts and the last update time no longer shift as they change.
- **Menus as grouped lists.** Automation and Reset servers show their options in grouped sections with small coloured icons, like iOS Settings. The Reset servers button shows a menu arrow when it opens a choice.
- **Text fields are their intended height.** Their padding was applied twice, which made every field in Settings about 50 pixels tall instead of 36.

### Removed
- **The phone dashboard is gone.** The Phone tab in Settings, the phone row in the Automation menu, the local web server, the phone page and the window screenshots it used are removed, together with the native capture bridge only it needed. Building from source no longer needs the Visual Studio C++ build tools. Discord alerts still ping your phone through Discord.

### A calmer dashboard, grouped by private server
- **Cards are grouped by private server.** With two private servers set, the dashboard shows a "Private server 1" and a "Private server 2" section, each with a heading that says how many accounts are there out of how many are assigned to it (for example 6/6) and whether they all joined. An account that had to fall back to the other server or the public game is shown where the manager sent it, and a "Public game" section appears when one did. Clients without a saved login sit in "Other clients". Cards can be dragged, or moved with Ctrl+Left/Right, within their server. On a very small window the headings step aside so the cards keep usable buttons.
- **Quieter cards.** A healthy account shows one muted line, "Joined · 1h 15m", and its memory. The coloured status pill only appears when something needs a look. The resource plan chip only shows when a plan other than the default is applied, and CPU moved into the memory tooltip.
- **One Automation menu instead of six header switches.** Away mode (Automatic, Sleep, At PC), automatic rejoin, the login and quiet-log restarts, Discord alerts and the phone dashboard are in one menu next to Activity. Its dot is green while something is acting, amber while switched-on fixes wait for you to be away, and grey when everything is off.
- **Small windows:** on dense cards Ignore is an icon, like Show and Restart, so all three stay clickable at 640×360.
- **Reset one server.** With two private servers, Reset servers asks which one: private server 1, private server 2 or both. Resetting one closes only the accounts on it, waits so it empties and resets, then rejoins them there. The accounts on the other server keep running.
- **Move to public servers.** Reset servers → Public servers closes the accounts on private servers and opens them on the game's normal public servers, 20 seconds apart, with no wait. They stay on public servers through restarts and reopens until Reset servers → Both servers sends everyone back to their private servers (or the manager is restarted). The dashboard shows them under "Public servers".
- **Accounts stuck on "Teleport Failed" restart by themselves.** The game moves every account to a new server every 13 to 15 minutes; when that fails, Roblox shows "Teleport Failed" (error 769) and the account stays stuck. The manager now reads that from the log on every refresh and restarts the account within about 30 seconds, away or not. Several stuck accounts restart one after another. On by default; a switch in the Automation menu turns it off. At most 4 times an hour per account.
- **Accounts start at least 20 seconds apart**, whatever starts them (Rejoin all, Reset servers, Restart, the automatic fixes), because accounts joining close together can fail their first teleport.
- **The login restart and the quiet-log restart are gone.** They restarted healthy accounts more often than stuck ones.
- **Reset servers waits 70 seconds, counted from when the last account has left.** It first waits until every closed client's game process is really gone, then 70 seconds, so the server is empty for a full minute before anyone rejoins.

### Fixes
- **The quiet-log restart can no longer restart several accounts at once.** Turned on, it restarted three healthy accounts within a minute, and one of those launches pulled in a Roblox update that closed every client. Now it waits 10 minutes after being turned on (it measures ten minutes of log), restarts at most one account every 10 minutes, and does nothing while 3 or more accounts are quiet together (then the game is quiet, not stuck). In the Automation menu only the switch itself toggles, not the text beside it, and every change to an automatic fix is written to Activity.
- **No account could be opened after the first-started client was closed** (for example by Reset private server 1): every new client crashed with "Roblox didn't open a new window" until all Roblox windows were closed. Roblox remembers the first client's window in a shared record that every client keeps open; a new client sends its launch there and crashes when that window is gone. The manager now clears that record when the client it names is gone.
- **Closing one client could close the others.** Clients were first asked to close their window, which Roblox (with its tray feature) ignores for that client and passes on to the other clients, which then left their games: Reset private server 2 closed all 12 accounts. Clients are now ended directly, which is also 4 seconds faster per account.
- **An account that had joined could be moved to the other server** because its window had not been matched to an account yet. The manager now waits 3 minutes and reads the accounts again before it moves one. Roblox crash-handler logs are no longer scanned when matching windows to accounts.
- Closing the manager could, rarely, fail with "The CancellationTokenSource has been disposed" when an account lookup finished at the same moment.

## v0.13.0: Private servers, Rejoin all, Reset servers and reliable restarts (pre-release)

Released 2026-11-28. Accounts are split over two private servers and fall back to the other server or the public game when one is full. Restarts and Rejoin all work again after Roblox started leaving hidden background processes behind.

### Private servers, Rejoin all and Reset servers
- **Two private servers, split exactly.** Paste two `roblox.com/share?code=…&type=Server` links in Settings → Accounts. With 12 accounts and "Accounts on private server 1" set to 6, six go to each server. Each account is given its server once, in dashboard order, and keeps it, so restarting, reopening or reordering cards never moves an account and a server never ends up over its limit. **Split accounts again** starts over from the current order. An account added later fills server 1 until it has its share. With only one link set, every account joins it.
- **Rejoin all** (button next to Refresh) opens every saved account that is not running, one at a time, each on its own server. It is available whenever at least one account is missing.
- **Reset servers** (Settings → Accounts) closes every running account with a saved login, waits one minute after the last one has left so the private servers empty and reset, then rejoins all accounts. It asks first, checks every login and link before closing anything, and raises no false alerts for the windows it closes. Ignored clients and clients without a saved login stay open, and a server with someone still in it will not reset (the activity log says so).
- **If a private server is full, the account tries the other one, then the public game.** A client that has not got into its private server after 2 minutes (full and waiting in line, or a problem with the link) is closed and started on the other private server; if it is stuck there too it joins the game's public server. A link that Roblox rejects moves on at once. A restart, reopen or Rejoin always tries the account's own private server first again. Every step is written to Activity, the incident log and the Discord channel (orange, no ping), saying which server failed and why.
- **Launches never overlap.** Every launch, from any button or automatic fix, waits until the previous one finished and the "Seconds between accounts" gap (5 to 120 seconds, 10 by default) has passed, and checks again that the account is not already running or still loading.

### Fixes: accounts restarting over and over
- **Healthy accounts were being restarted as "login lost".** The login check counted every HTTP 401 in the Roblox log. In an event game a healthy client gets a 401 from `apis.roblox.com` (event polling) every few seconds, which looked like a lost login. Those game-feature 401s are ignored now, and an account is not login-restarted within 10 minutes of being started or while it has two windows.
- **An account that is still loading is never started a second time.** A private server join can queue for minutes; after 3 minutes the manager used to treat the account as gone and start a duplicate, and the two windows kicked each other ("joined from another device"). A launched client that is still loading now counts as running for up to 15 minutes.
- **A second window of the same account is closed, not restarted.** If one window shows "joined from another device" while another window of that account is fine, the disconnected one is closed and the healthy one is left alone.

### Fixes: clients that were not recognised or not restarted
- **Restart / reopen failing with "Roblox didn't open a new window".** Roblox leaves a hidden background process behind whenever a client exits. A client started afterwards tried to hand its launch to it, failed and exited at once. The manager now closes those idle background processes (no window, small memory, older than 45 seconds) before every launch.
- **"Connection Failed (error 279)" is now seen as a disconnect.** Roblox retries a lost connection by itself and writes a new join line, which made the tile look joined; the "Failed to connect to server" line that follows is now read as a disconnect, so Auto-reopen restarts the client.
- **Accounts whose first join is far into a long log, or whose log was deleted by Roblox, are recognised.** The account is also read from the join lines of the whole log, and a recognised window keeps its account for as long as it runs.
- **Auto-reopen restarts a disconnected client after 2 minutes** (was 5).
- **Rejoin all only opens accounts that are really closed.** It first reads the account of any window that is not identified yet, skips an account that became active while it was working, and no longer waits out the launch gap for it.
- **Reset servers is also a toolbar button** (next to Rejoin all). It is always clickable, says why if it cannot run right now, asks first with "No" as the default, then closes every running account, waits 1 minute and opens them all again.

## v0.12.0: Several clients at once, disconnect detection and restart, incident log (pre-release)

Released 2026-11-25. Reopening a disconnected account and pinging only for real problems both work now. Auto-reopen is still off until you switch it on.

### Several clients at once
- **Opening many accounts now works.** Starting a second Roblox client made the first one leave its game, because clients share a named event (`ROBLOX_singletonEvent`). Before each launch the manager now closes that one handle in the running clients, so all of them stay open. See the README for what this does and does not touch.

### Stuck clients
- **Experimental, off by default: restart a client whose log goes quiet** (under 100 activity lines in 10 minutes). Healthy AFK clients can be that quiet in some games, so it may restart accounts that are fine. Error boxes such as "Teleport Failed" are not in the log, so use the Restart button for those.
- **Restart button on every card.** Closes that client and reopens it from its saved login, no cooldown.

### Header status chips
- **See what is on or off at a glance.** The header now has **Login fix**, **Quiet fix** and **Phone** chips next to Alerts and Rejoin, each with an on/off dot. Login fix and Quiet fix can be clicked to toggle.

### Incident log
- **`incidents.log` records what happened overnight.** One line per event: time, account, what went wrong (including Roblox's own disconnect reason, such as "authentication failure") and what the manager did about it (closed and reopened from the saved login, or that the fix failed). It is written even when you're at the PC and rotates at 1 MB. It sits in the manager's settings folder.

### Fewer pings
- **Only important problems ping you.** A disconnect or closed window that Auto-reopen is fixing is posted in orange with no ping, and turns green when the account is back. You are pinged when a fix fails or is given up, when something is still down 15 minutes after it was reported, when a frozen or stuck account has no automatic fix, and when the manager itself crashes or was not closed properly (power loss, forced close).
- The fix taken is posted to the channel too ("Fix: closed the stuck client and reopened it").

### Fixes
- **A disconnected client is now actually restarted.** Auto-reopen skipped any account whose window was still open, which is exactly the state of a client sitting on a disconnect screen, so it never restarted one. It now closes the stuck client and reopens it from the saved login after 5 minutes.
- **A disconnect is no longer missed in a busy game.** The manager only looked at the first and last 128 KB of each Roblox log. A busy game writes that much in minutes, so a disconnect older than that was never seen and the card kept saying "Joined" (and the account was never restarted). It now follows every join and disconnect line as the log grows.
- The disconnect alert now says when an account has no saved login and so cannot be restarted automatically.
- **Disconnects are now detected.** The log reader missed the lines Roblox writes when the server connection ends ("Client has been disconnected with reason…", "Lost connection with reason…"), so a client left on an error screen (such as error 257) stayed "Joined" with no alert and no rejoin. Both are recognized now.
- **Auto-rejoin waits 5 minutes** (was 60 seconds) before closing and restarting a disconnected client, so one that reconnects by itself is left alone.

## v0.11.0: Discord alerts, live status board, Settings page (pre-release)

Released 2026-11-25. Everything new is optional and off until you set it up. Nothing stores or asks for your password.

### Discord alerts (Settings → Alerts)
- **Alerts to your phone.** Add a channel webhook and the manager messages Discord when an account disconnects or is kicked, its game or window closes, it freezes, or Roblox ends its login. Add your Discord user ID to get a real ping.
- **Only when you're away.** A header chip shows **At PC**, **Away** or **Sleep**. You count as away after 2 minutes without keyboard or mouse (changeable). Closing a client yourself at the PC never pings you. **Sleep mode** counts you as away even while you use the PC.
- **No spam.** Events that arrive together are one message, and when an account comes back the bot **edits the original alert** (green line, "back at 03:41") instead of posting again. Capped at 30 messages an hour.
- **Live status board.** One message lists every account (joined, joining, closed, disconnected, not running) and is edited in place when something changes. It can have **its own channel**, apart from the alerts and log channel. When the manager closes, the board is marked "manager closed".
- The webhook address is stored encrypted for your Windows user, sent only to Discord, never logged. Messages can only mention you.

### Automatic rejoin (off by default)
- **Reopen crashed or kicked accounts while you're away.** A closed window, or a client kicked and left on the error screen, is started again from its saved login. It waits 25 seconds, handles one account at a time, and reopens each account at most 3 times an hour (24 in total). It never acts while you're at the PC.
- **Open selected** accounts, and **Seconds between accounts** (5 to 120) for launches.
- A clear message when Roblox refuses a second client, instead of a silent failure.

### Interface
- **Settings page** with five tabs (Accounts, Alerts, Layout, Plans, Phone). Arrange, Plans and Mobile moved into it. Activity, Offline and Ignored stay in the header.
- **Alerts** and **Rejoin** chips in the header show **on**, **standby** or **off** with a colored dot.
- Buttons and tabs have matching icons. Buttons squish when pressed, switches slide, panels fade and slide in. All animation is skipped when Windows animations are off.
- **Back up / Restore settings** (names, order, ignored accounts, window positions; never logins).
- Dark password boxes, refreshed screenshots.

### Security and privacy
- The in-app login window now only allows Roblox's own https pages; links, redirects and pop-ups to anything else are blocked.
- Discord webhook addresses must be real `discord.com` webhook addresses; redirects are not followed.
- Automated tests can no longer touch a real settings folder, saved logins or webhook (they use a temporary folder).
- No known vulnerable packages. See [SECURITY.md](SECURITY.md) to report a problem.

### Good to know
- A saved login is as powerful as your password. Don't use this on a shared PC.
- Running several Roblox clients at once still needs Roblox's single-instance limit lifted by a tool you choose. The manager only starts the clients.
- If the PC loses power, no alert can be sent, so silence is not proof that everything is fine.

## v0.10.0: Open accounts, arrange windows (pre-release)

Optional, and off until you save a login. Nothing here stores a password.

### New
- **Open closed.** One button (plus a per-account **Open**) starts every saved account that isn't running, 10 seconds apart, in the game you set.
- **Log in to add an account.** Roblox's own login page in an embedded browser. You type your own password; only the resulting session is saved, encrypted for your Windows user. You can also paste a cookie.
- **Game to open.** Paste a game link or place id in Settings → Accounts.
- **Arrange.** Grid on the monitor you choose, with an optional maximized main client.
- **Save positions.** Each account's window goes back to its saved spot when reopened.
- **Restart an account when Roblox ends its login** (off by default). Detects a burst of 401 errors in the client's log, then restarts only that account. At most 4 per hour.

### Details
- Accounts are started by running `RobloxPlayerBeta.exe` directly. The `roblox-player:` link is never used, because its installer closes every running client.
- Adds one dependency, Microsoft.Web.WebView2, for the login window.
- Web requests identify themselves honestly as this tool.
- Removed the launcher script `Run.cmd`. Run `RobloxAfkManager.exe` directly.

## v0.9.0: Offline accounts (pre-release)

One of your accounts closed and you can't tell which? The manager now remembers.

### New
- **Offline panel.** A new **Offline** button in the header lists every account that ran in the last 24 hours but isn't running now. Each entry shows the account's avatar, name, last game and when it was last seen ("last seen 14 min ago").
- **Copy name.** One click copies the account name, so you know exactly which login to open.
- **Forget.** Hide an account you closed on purpose. It comes back to the list automatically the next time it runs and closes again.
- **Header health chip** now reads **"N offline"** in amber when everything running is fine but expected accounts are missing. Red still means a running client needs attention.

### Details
- Saved profiles now also store each account's last known username, last game and last-seen time, locally in `%LOCALAPPDATA%\RobloxAfkManager\workspace.json`. Older settings files load without changes.
- Last-seen times are saved when the set of running accounts changes, at least every five minutes, and when the manager closes normally.
- For the first two minutes after start (or until every running client is identified), the offline count waits, so clients still being identified aren't reported as offline.
- Ignored accounts never appear in the Offline list.

### Good to know
- Tracking starts once you run v0.9.0. Accounts that closed before you upgraded can't be listed.

## v0.8.0: First public test version (pre-release)

- New "night shift" look: near-black canvas, violet accent, moon mark.
- Color-coded session status on every card, with red cards for clients that need attention.
- Header health summary: all clear / needs attention, joined count, combined RAM.
- Unread badge on Activity, count badge on Ignored, live dot on Mobile.
- Redesigned Plans, Mobile, Ignored and Activity panels.
- Matching redesign of the phone dashboard.
- MIT license, security policy and issue templates.
