<div align="center">

# Nailmates

<img src="docs/images/moths.gif" alt="Two moths meet over a silver flourish" width="800">

**A two-player co-op mod for Hollow Knight on Steam**

Find your partner on the map, fight a boss together or carry each other to safety.

Public preview **0.24.1** · Both players need game version **1.5.78.11833**.

[**Download Linux x86-64**](https://github.com/zeotyx/Nailmates/releases/download/v0.24.1/Nailmates-0.24.1-Linux-x86_64.tar.gz) · [**Download Windows installer**](https://github.com/zeotyx/Nailmates/releases/download/v0.24.1/Nailmates-Setup-0.24.1.exe)　·　[Player guide](https://zeotyx.github.io/Nailmates/)　·　[Roadmap](ROADMAP.md)　·　[Changes](CHANGELOG.md)

</div>

[Watch the gesture previews](https://zeotyx.github.io/Nailmates/#gestures) · [Installation](#install) · [Controls](#default-controls)

## From the development builds

<p align="center">
<img src="docs/images/gestures.gif" width="360" alt="Five game captures in sequence showing a high five, dance, hug, piggyback ride and rest">
<br><em>High five · Dance · Hug · Piggyback · Rest</em>
</p>

These stills come from a 0.26 playtest. The public download above remains **0.24.1**. The [development roadmap](https://github.com/zeotyx/Nailmates/blob/codex/nailmates-0.28/ROADMAP.md) tracks work through 0.28, including flower and kiss gestures.

<details>
<summary>See the new menus and lobby design</summary>

<img src="docs/images/title-026.png" width="48%" alt="Multiplayer under Start Game"><img src="docs/images/menu-026.png" width="48%" alt="The four co-op menu categories">

The title and menu are 0.26.1 screenshots. The lantern lobby below is a 0.27 design mockup with private skins. The public package includes the normal Knight.

![Lobby design with Little Grimm and Lace](docs/images/lobby-027.png)

</details>

## 0.24.1 • Linked campaigns

Choose **Multiplayer** on the title screen. On each PC, copy a normal save into an empty slot and continue that campaign. Host or join, meet in the same room outside combat, then both choose **F12 → Campaign → Pair campaigns**. Only pair once. Returning campaigns link automatically when you meet. A linked slot remembers its partner. Use a separate campaign for another pairing.

The merge keeps supported movement abilities, spells, nail arts, boss and Dreamer milestones, station access, doors, shortcuts and selected NPC introductions. Geo, collectibles, consumables, benches, branching quest decisions and individual scene objects remain local. Re-enter a room to refresh its state. This preview does not synchronize every quest or scripted scene.

Quit to the title screen outside combat to request an automatic checkpoint. For manual confirmation, choose **Save checkpoint together** and confirm the same **Matched** timestamp on both computers. Multiplayer can recover an unreadable campaign from verified local checkpoints. Progress after the last good save can be lost. Back up your entire save directory before upgrading. Keep session files private.

<details>
<summary>Connection settings, adventure tools and earlier changes</summary>

## 0.23.1 • Playing together

1. Hosts can copy a private invite link from Friends. Paste the full link into Join Game.
2. Versioned links catch a mismatched release before joining. Plain room codes still work without this check.
3. Refresh fight requests a fresh host snapshot in the same room.
4. Auto, Stable and Responsive motion profiles adjust partner smoothing.
5. The Connection page shows median round-trip time and jitter across recent ping replies.
6. Unchanged cosmetic updates are sent less frequently with periodic refreshes.
7. A short directional hint identifies the source of a hit that cost health.
8. The rescue prompt shows the partner's remaining countdown.
9. Nearby prompts show the current key and cost for giving SOUL or a ward.
10. Pin your partner's objective to your HUD outside combat.

Use Connection to change motion, refresh a fight or toggle direction and goal hints. Use Journal to enter an objective. Update both players together. Keep invite links private.

## 0.23.0 • Adventure

Open Adventure from the co-op menu to save three character looks, choose titles, adjust RGB nail colors, scale partner masks and view session history. Inventory summaries require opt-in each session. Godhome adds personal time goals, per-arena records and optional victory photos. Photos use a recent combat frame to avoid the white transition. Find them under Nailmates/Victories in the game's save directory.

Install the same version on both computers. Public packages include the normal Knight. Boss sync is experimental.

</details>

## Before you download

Each player needs a copy of **Hollow Knight 1.5.78.11833** on Steam and an internet connection. The installer downloads Modding API 77, HKMP 2.4.3 and HkmpPouch 2.0.0r automatically. Use the same public preview on both computers. The mod uses a hosted relay. No port forwarding or VPN is needed.

| Platform | Status |
| --- | --- |
| Windows PC, Steam game build | Primary target. Native Windows verification pending |
| Linux running the Windows game through Wine | Previous development build tested with two clients. Public preview pending full gameplay testing |
| Native Linux x86-64 | GTK installer available. Native gameplay testing pending |
| macOS, consoles, other game versions | Unsupported in this release |

## Install

**Linux x86-64** — Extract the Linux archive and open **Nailmates**. Requires Python 3, GTK 3 and PyGObject. Select **Install Nailmates** or **Check and install**. The launcher detects Proton or native Steam files and adds itself to the Games menu after success. Existing custom builds are preserved.

Linux launcher revision 3 uses the Steam client that manages your selected library, including standard and Flatpak Steam. To upgrade, extract the new archive, open Nailmates, choose the modded folder and select **Check and install**. Both Play buttons use the saved library after installation. If ownership is unclear, the launcher stops and asks you to check Steam Storage. Steam handles Proton for Windows game files.

**Windows**

1. Close the game and back up your saves. Confirm your Steam game version is **1.5.78.11833**. The installer does not change game versions.
2. Run [Nailmates-Setup-0.24.1.exe](https://github.com/zeotyx/Nailmates/releases/download/v0.24.1/Nailmates-Setup-0.24.1.exe) and click **Install Nailmates**. No separate mod manager is required.
3. Steam libraries are detected automatically. If prompted, select the folder containing `hollow_knight.exe`. Wait for the confirmation before starting the game.
4. Launch the game, load a save and pause. Both players should install this public version.

**Already installed?** Setup checks the existing files first. If all 12 match, it finishes without downloading or rewriting them. Missing dependencies are restored. Different mod versions require confirmation before replacement. If setup finds another copy, including a renamed DLL or disabled mod, it shows the path and stops. Move the extra copy outside Mods or re-enable the disabled copy in its usual folder, then retry.

The installer fetches pinned releases from GitHub, checks their SHA-256 hashes, installs all 12 DLLs and verifies the result. It backs up replaced files beside the originals. If installation fails, it attempts rollback. Close the game before rerunning to repair. If you have disabled copies in Lumafly, enable them first.

**Manual option** — For a game already running API 77, HKMP and HkmpPouch, extract the SharedBoss folder from [the mod ZIP](https://github.com/zeotyx/Nailmates/releases/download/v0.24.1/Nailmates-0.24.1.zip) into `hollow_knight_Data/Managed/Mods`. SharedBoss is the internal mod name.

### Manage an installation

- Use **Check files** for a read-only diagnosis. **Test relay** checks the public health endpoint, independently of the game.
- Choose 0.21.0 or bundled 0.24.1. The optional automatic download checks GitHub when installing for newer compatible 0.24.x packages with a SHA-256 digest. It does not run in the background. Version changes still ask before replacing conflicting files.
- Setup copies local Windows user*.dat* saves to `%LOCALAPPDATA%\Nailmates\Backups` before changes. Keep your own cloud and alternate profile backups.
- Use **Launch game** when setup finishes. English and Czech controls are available. Technical diagnostics remain in English. Turn off **Motion** to freeze the header.
- Close Hollow Knight and use **Uninstall** to restore the state before this installer changed files. Keep `Nailmates.restore` and the adjacent DLL backups. Changed files or missing backups stop restoration. If you upgraded an older installation, uninstall may restore that version. Legacy installations without a record require manually removing SharedBoss from Mods. Leave dependencies used by other mods installed.

### Wrong game version?

Setup checks the game files before downloading. If they do not match, it opens the version guide and requests Steam’s game properties. Under **Game Versions & Betas**, choose **1.5.78.11833 – Previous version**, wait for the update and choose **Install Nailmates**. If the shortcut fails, right-click Hollow Knight in Steam and open Properties manually.

![Version guide](docs/images/version.png)

## Meet in game

**Host** — Choose a distinct player name, select **Host Game**, name the room and press **Host**. Click the room code to copy it. Private rooms stay out of the directory. Listed rooms can be found by anyone using this relay.

**Guest** — Choose **Join Game**, enter the code and select **Join**. If the host set a password, enter it under Name / Password first. Use a disposable room password. The relay processes room credentials and game traffic. Anyone with access to a room can see its multiplayer activity.

Open **F12 → Party** for chat and optional automatic gesture acceptance. Visit **Room rules** to change rescue time, team strikes and healing. Use the map to find your partner. When eligible, confirm travel twice, then close the map. The default cost is 50 Geo on landing. Travel can bypass progression. Sharing progress can permanently change a save.

<div align="center">
<img src="docs/images/party.png" width="44%" alt="Party settings">
<img src="docs/images/rules.png" width="44%" alt="Host room rules">
</div>

## Campaigns

For the supported fields, recovery behavior and test limits, read [Linked campaigns](VERIFICATION-0.24.md).

## Default controls

| Key | Action |
| --- | --- |
| F1 / F2 / F3 / F4 | Wave / bow / laugh / heart |
| F5 | Sit. Rest together to heal when enabled |
| F6 / 7 / 8 | Hug / hold hands / carry a downed partner |
| 9 / 0 | Toggle photo mode / capture a photo |
| Tab / R / T | Gesture wheel / ready / confirm paid travel |
| B / N | Piggyback / rest together |
| F12 | Companion menu and controls |

Use the number row. Stand close together outside combat and press the same action on both clients within nine seconds. Repeat to release. Carrying does not pause the downed timer. Put your partner down on safe ground and stay close to revive.

## Preview limits

Boss synchronization is experimental. Report the arena, phase and which player saw the problem in [Issues](https://github.com/zeotyx/Nailmates/issues). The public build includes the normal Knight only. Earlier private builds use a different relay. The public relay limits sessions to four hours. Rehost if a room closes.

[Build from source](CONTRIBUTING.md) · [License](LICENSE) · [Credits](CREDITS.md)

Unofficial fan project. Hollow Knight belongs to Team Cherry.

## Verify installer provenance

From the download directory, run the command for your platform with GitHub CLI. Replace the version for later releases.

```sh
gh attestation verify Nailmates-Setup-0.24.1.exe --repo zeotyx/Nailmates --signer-workflow zeotyx/Nailmates/.github/workflows/installers.yml --deny-self-hosted-runners
gh attestation verify Nailmates-0.24.1-Linux-x86_64.tar.gz --repo zeotyx/Nailmates --signer-workflow zeotyx/Nailmates/.github/workflows/installers.yml --deny-self-hosted-runners
```

For [0.24.1](https://github.com/zeotyx/Nailmates/attestations/84266153), the workflow matched the already published installers to pinned hashes and packaged them unchanged. They were originally compiled locally. Later releases compile both installers from tagged source with the supplied public mod DLL. This check covers the release workflow and exact file bytes. It provides neither a Windows publisher certificate nor a malware verdict.

### Publishing a preview

Update the version in the installer sources and packaging scripts. Push the release commit, prepare the public mod ZIP and SHA-256 sidecar under build, then run `bash scripts/publish-installers.sh VERSION NOTES_FILE "Release title"` with a maintainer account. Publishing the release triggers the installer workflow automatically. Leave the installer asset names free for Actions. The workflow verifies both downloads after upload. A manual run can recover a failed build before upload. Existing assets are never overwritten.
