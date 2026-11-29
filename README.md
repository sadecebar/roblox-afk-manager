<p align="center">
  <img src="docs/images/banner.svg" alt="Roblox AFK Manager: every client on one quiet, black screen" width="100%">
</p>

<p align="center">
  <img alt="Windows 10/11 x64" src="https://img.shields.io/badge/Windows-10%20%7C%2011%20x64-0A84FF?style=flat-square&labelColor=1C1C1E">
  <img alt="Free and open source, MIT license" src="https://img.shields.io/badge/free-MIT%20license-30D158?style=flat-square&labelColor=1C1C1E">
  <img alt="Never sees your password" src="https://img.shields.io/badge/passwords-never%20seen-30D158?style=flat-square&labelColor=1C1C1E">
</p>

<p align="center">
  <a href="#-download-and-install">Download</a> ·
  <a href="#-first-start">First start</a> ·
  <a href="#-everyday-use">Everyday use</a> ·
  <a href="#-private-servers-and-reset-servers">Private servers</a> ·
  <a href="#-automation">Automation</a> ·
  <a href="#-discord-alerts">Discord alerts</a> ·
  <a href="#-questions-and-problems">Help</a>
</p>

---

**Roblox AFK Manager** is a free Windows app for keeping several Roblox accounts running at the same time, for example to AFK-farm a game on all your alts. It opens your accounts for you, puts them on your private server, and shows every account on one screen as a card with a live picture of the game. When an account crashes, gets kicked or gets stuck, you see it right away, and the app can fix it by itself while you're away.

It **never plays for you**, never touches the game itself, and **never sees your password**: you log in on Roblox's own page.

<p align="center">
  <img src="docs/images/dashboard.png" alt="The dashboard: twelve accounts on two private servers" width="100%">
  <br><sub>Twelve accounts on two private servers. With real games running, every card shows a live picture of that game.</sub>
</p>

## 📥 Download and install

1. Open the [**latest release**](../../releases/latest) and download the file `RobloxAfkManager-v…-win-x64.zip` under **Assets**.
2. Right-click the ZIP → **Extract All…**, and put the folder anywhere you like (for example your Desktop). Keep all files in the folder together.
3. Open the folder and double-click **`RobloxAfkManager.exe`**.

**The first time, Windows may say one of these:**

- **"Windows protected your PC"** (blue window): click **More info → Run anyway**. This appears for apps from small developers that don't pay for a code-signing certificate. The app is open source; you can read every line of it here.
- **"You must install .NET Desktop Runtime to run this application"**: click **Yes**, download the **.NET Desktop Runtime 10 (x64)** installer it opens, run it, then start the app again. You only do this once. (Direct link: [.NET 10 downloads](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) → *.NET Desktop Runtime* → *Windows x64*.)

No installer, no admin rights, nothing runs in the background after you close it.

> **Needs:** Windows 10 (version 1903 or newer) or Windows 11, 64-bit. To update later, download the new ZIP and replace the folder; your settings are kept.

## 🚀 First start

When no Roblox is running, the app shows a short guide with three steps. Each step gets a green tick when it's done.

<p align="center">
  <img src="docs/images/welcome.png" alt="The welcome guide: add accounts, choose the game, open them" width="640">
</p>

**1. Add your Roblox accounts.** Click **Add account**. Roblox's own login page opens in a small window: log in as usual (including any 2-step code). When you're in, the window closes and the account is saved. Repeat for every account.

> Your password goes only to Roblox; the app never sees or stores it. What it keeps is the login session, encrypted so that only your Windows user on this PC can read it. Anyone with that session can use the account, so **don't save logins on a PC other people use**.

**2. Choose the game.** Click **Choose game** and paste the game's address from your browser (it looks like `roblox.com/games/123456/Game-Name`).

Want your accounts on **your own private server**? Also paste the server's link: on the game's page open the **Servers** tab, find your private server, open its **⋯** menu and choose **Copy Link**. It looks like `roblox.com/share?code=…&type=Server`. Have more accounts than one server holds? Paste a second private server and choose how many accounts go to server 1. See [Private servers](#-private-servers-and-reset-servers).

**3. Open them.** Click **Open**. The accounts start one at a time, 20 seconds apart (Roblox can fail with *"Teleport Failed"* when accounts join too close together), and each one appears as a card.

That's it. From now on, **Rejoin all** in the top bar opens every saved account that isn't running.

> Already start Roblox yourself? Those windows show up as cards too, with no setup. The app works as a pure dashboard without any saved logins.

**Lost?** Click **Help** (the **?** in the top bar) for a tour of every button, right inside the app. And hovering over any button tells you what it does.

## 🧭 Everyday use

### The cards

Every card is one running Roblox window, with a live picture of the game. **Click the picture** to bring that game to the front.

The dot next to the name tells you how the account is doing:

| | |
| --- | --- |
| 🟢 **Joined** | In the game and fine. The time shows how long it has been in. |
| 🔵 **Joining** | Starting up or joining the server. |
| 🟠 **Minimized** | The window is minimized or on another desktop, so its picture can't update. |
| 🔴 **Needs you** | Disconnected, kicked, stuck joining or not responding. The card turns red too. |
| ⚪ **Unknown** | The app couldn't read this account's state yet. |

The buttons under each picture:

| Button | What it does |
| --- | --- |
| **Show** | Brings the game to the front. |
| **Restart** | Closes this account and opens it again. Handy when one is stuck. |
| **Ignore** | Hides the window you are playing on yourself, so nothing in the app touches it. Get it back from **Ignored** in the top bar. |
| ✏️ Pencil | Renames the card (names usually appear by themselves within a minute). |

Drag a card onto another to swap them, or select one and use `Ctrl+←` / `Ctrl+→`. Your game windows don't move.

> Keep the game windows **open, not minimized**: a minimized game stops drawing, so its picture freezes. Covering them with other windows is fine. **Restore windows** un-minimizes them all.

### The top bar

| Button | What it does |
| --- | --- |
| **Fill / Fit** | Crop the pictures to fill the cards, or show the whole game. |
| **Refresh** | Looks for Roblox windows again. |
| **Rejoin all** | Opens every saved account that isn't running. |
| **Reset servers** | Restarts your private server(s): see [below](#-private-servers-and-reset-servers). |
| **Restore windows** | Un-minimizes the games so their pictures come back. |
| **Automation** | What the app fixes by itself: see [Automation](#-automation). |
| **Activity** | What happened recently: disconnects, restarts, rejoins. |
| **Offline** | Accounts that ran in the last 24 hours but are closed now, so you know which one dropped. |
| **Ignored** | Windows you hid with Ignore. |
| **Help** | A short guide to everything, inside the app. |
| **Settings** | Accounts and game, Discord alerts, window layout, and lighter CPU use. |

The **bottom bar** shows the last thing that happened, and on the right whether all accounts are fine, how many have joined and how much memory they use together.

## 🔁 Private servers and Reset servers

With a private server link set (Settings → Accounts), every account joins that server. With two servers, the first accounts in dashboard order go to server 1 and the rest to server 2 (you choose how many), and the dashboard groups the cards per server. If Roblox refuses a private server link, the account joins the normal game instead and the app tells you.

<p align="center">
  <img src="docs/images/reset-servers.png" alt="The Reset servers menu" width="360">
</p>

**Reset servers** gives you a fresh server: it closes the accounts, **waits until the last one has left and then 70 more seconds** so the private server shuts down and restarts, and then opens the accounts again, 20 seconds apart. With two servers you pick server 1, server 2 or both; the other server keeps running. The app always asks before closing anything.

**Public servers** (in the same menu) moves your accounts from the private server to the game's normal public servers, without the wait. They stay on public servers, also when restarted, until you choose **Both servers** (or restart the app).

## 🤖 Automation

The **Automation** menu in the top bar holds everything the app does on its own. The dot on the button is green while something is active, amber while it waits for you to be away, and grey when everything is off.

<p align="center">
  <img src="docs/images/automation.png" alt="The Automation menu" width="420">
</p>

- **Away mode.** *Automatic*: you count as away after a few minutes without touching the keyboard or mouse (you choose how many in Settings → Alerts). *Sleep*: always away, even while you use the PC, for example when you're watching something. *At PC*: never away.
- **Rejoin accounts that crash or get kicked** (off at first). While you're away, an account whose game closed or that got kicked is opened again from its saved login. At the PC nothing is reopened, so closing a game yourself is always respected. At most 3 times an hour per account (then it stops and tells you in Activity) and 24 an hour in total.
- **Restart an account stuck on "Teleport Failed"** (on at first). Many games move players to a new server now and then; when that fails, Roblox shows *"Teleport Failed"* (error 769) and the account just sits there. The app sees it in Roblox's log and restarts that account within about 30 seconds, away or not. At most 4 times an hour per account.

Everything the automation does is written to **Activity**.

## 🔔 Discord alerts

Away from your PC? The app can post to a Discord channel when something goes wrong, and ping your phone through Discord.

1. In Discord, open your channel's settings → **Integrations → Webhooks → New Webhook → Copy Webhook URL**.
2. In the app: **Settings → Alerts**, paste it and click **Save**, then **Test**.
3. Want your phone to buzz? Also paste your **Discord user ID** (in Discord: Settings → Advanced → Developer Mode on, then right-click your name → Copy User ID). Without it, messages arrive silently.

<p align="center">
  <img src="docs/images/settings-alerts.png" alt="Settings → Alerts" width="420">
</p>

What you get:
- A message when an account **disconnects or gets kicked**, its **game closes**, it **freezes** or **gets stuck joining**, or Roblox **ends its login**. Several problems at once arrive as one message, so twelve dropped accounts are one ping, not twelve.
- When an account **comes back**, the original message is **edited** (its line turns green with the time) instead of pinging you again.
- Alerts are only sent **while you're away** (see Away mode), so closing a game yourself never pings you. When you step away you get one quiet message listing accounts that were already down.
- **Live status board** (optional): one message listing every account with a coloured dot, kept up to date by editing it, so the channel never fills up. Give it its own channel by pasting a second webhook.
- The app also posts when it starts and when it's closed normally. If the PC loses power nothing can be sent, so silence doesn't prove everything is fine.

The webhook address is stored encrypted on your PC and sent only to Discord. Messages contain account names, what happened and when, nothing else. **Turn off** deletes the webhook from your PC.

## ⚙️ Other settings

- **Settings → Layout**: put all game windows on a grid on the monitor you choose (**Arrange now**), optionally with one main window maximized. **Save current positions** remembers where every account's window goes; they open there from then on.
- **Settings → Plans**: make the games lighter on your CPU. **Low / Balanced / High** change how Windows prioritizes background games (they don't cap FPS). An optional **RAM limit** per game helps on PCs with little memory; set it too low and games stutter. Everything is undone when you close the app.
- **Settings → Accounts → Backup**: save names, card order, ignored accounts and window positions to a file. Saved logins are never included.

## 🔒 Privacy and safety

**The app:**
- reads Roblox's window and process information (title, position, CPU, memory) and small parts of Roblox's **log files on your PC**, to know which window is which account and how it's doing;
- asks Roblox's **public** website for usernames, avatars and game names;
- if you save logins: keeps each login session **encrypted for your Windows user** and sends it **only to roblox.com**, to open that account;
- if you set up alerts: sends account names and what happened to **your own Discord channel**;
- keeps everything else on your PC, in `%LOCALAPPDATA%\RobloxAfkManager`. Delete that folder to reset the app completely.

**The app never:**
- ❌ sees, asks for or stores your **password**;
- ❌ changes the game, reads or writes game memory, or plays for you;
- ❌ sends anything anywhere else, uploads your logs, or records your screen;
- ❌ closes or restarts a game by itself, unless you press Restart or Reset servers, or turned on an Automation fix.

**Good to know**
- **Running several Roblox windows at once** isn't something Roblox supports by itself: normally a new window makes the others leave their game. To prevent that, the app closes one shared Roblox handle in the running Roblox processes before each start (the same as "Close Handle" in Process Explorer). It changes nothing in the game and reads no game memory, but it does reach into Roblox's processes.
- A saved login stops working when you log out of that account everywhere or change its password. Click the **log in again** icon next to it in Settings → Accounts.
- **Roblox's rules** decide whether using several accounts or AFK farming is allowed in the game you play. This app doesn't make anything allowed; using it is your responsibility. Read the [Roblox Terms of Use](https://en.help.roblox.com/hc/en-us/articles/115004647846).

## ❓ Questions and problems

**A card is black or says "Waiting for preview".**
The game is minimized, on another virtual desktop, or still loading. Click **Restore windows**.

**A card says "Client 03" instead of the account name.**
Names appear once the game has finished joining, usually within a minute. Or click the pencil and type it.

**"Set a game first" / the Open button is greyed out.**
Paste the game link in Settings → Accounts (step 2 of [First start](#-first-start)).

**An account keeps showing "Teleport Failed".**
Leave **Restart an account stuck on "Teleport Failed"** on in Automation; the app restarts it within about 30 seconds. It happens more when accounts join close together, which is why they always start at least 20 seconds apart.

**Accounts closed and I don't know which.**
Open **Offline**: it lists every account that ran in the last 24 hours and is closed now. **Rejoin all** opens them.

**An account's login stopped working.**
Settings → Accounts → the **log in again** icon next to it.

**Does this stop Roblox's 20-minute idle kick?**
No, the app doesn't send any input to the game. Many AFK games handle that themselves; otherwise Automation can rejoin kicked accounts while you're away.

**Is it safe to close the app?**
Yes. Your games keep running, and every Windows setting the app changed is put back.

**Something else is wrong.**
Open an [issue](../../issues) and describe what you did and what happened. Logs are in `%LOCALAPPDATA%\RobloxAfkManager\Logs`; remove account names and IDs before sharing them.

## 🛠️ For developers

**Build:** install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) (x64), then:

```powershell
git clone https://github.com/sadecebar/roblox-afk-manager.git
cd roblox-afk-manager
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1 -Publish
```

This builds Release, runs the tests, and writes a ready-to-run folder and ZIP to `artifacts\`. Desktop UI tests need an interactive Windows session: `.\tests\run-desktop-tests.ps1 -Configuration Release`. See [docs/TESTING.md](docs/TESTING.md).

```text
src/RobloxAfkManager.Core/              Identity, layout, session parsing and resource-policy logic
src/RobloxAfkManager.Engine/            Everything the app does, with no user interface (launching, logins, alerts, logs, settings)
src/RobloxAfkManager.Platform.Windows/  Win32 behind the engine's interfaces: windows, processes, idle time, DPAPI
src/RobloxAfkManager.App/               The WPF window (MVVM) and live previews (DWM)
samples/                                A console view on the same engine (not shipped)
tests/                                  Automated, desktop UI and native tests
tools/                                  Icon export and repository privacy check
docs/                                   Implementation notes
```

| Guide | About |
| --- | --- |
| [ENGINE.md](docs/ENGINE.md) | The engine contract: what the window may read and call |
| [SESSIONS.md](docs/SESSIONS.md) | Alerts, session states and saved profiles |
| [TESTING.md](docs/TESTING.md) | Automated and manual tests |
| [UI-DESIGN.md](docs/UI-DESIGN.md) | Layout and visual design |
| [WIN32.md](docs/WIN32.md) | Windows and DWM implementation notes |
| [REPOSITORY.md](docs/REPOSITORY.md) | Keeping personal data out of commits |

Bug reports and ideas are welcome in [Issues](../../issues), pull requests too: run `.\build.ps1` and `.\tools\Check-Repository.ps1` first. Not wanted: gameplay automation, anti-idle input, memory reading or code injection. Found a security problem? Please report it privately: see [SECURITY.md](SECURITY.md).

## 📝 What's new

See the [changelog](CHANGELOG.md).

## 📄 License

[MIT](LICENSE): free to use, change and share.

<sub>Roblox AFK Manager is an independent project. It is not affiliated with, endorsed by or sponsored by Roblox Corporation. "Roblox" is a trademark of Roblox Corporation. The app icon and banner are original artwork.</sub>
