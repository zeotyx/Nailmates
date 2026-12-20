<div align="center">

# Nailmates

**Two players. One journey through Hallownest.**

Fight bosses together, find your partner on the map, and carry them to safety.

[**Download 0.21 preview**](https://github.com/zeotyx/Nailmates/releases/download/v0.21.0/Nailmates-0.21.0.zip)　·　[Player guide](https://zeotyx.github.io/Nailmates/)　·　[Roadmap](ROADMAP.md)　·　[Changes](CHANGELOG.md)

</div>

## Before you download

Each player needs a copy of **Hollow Knight 1.5.78.11833**, **Modding API 77**, **HKMP** and **HkmpPouch**. Use the same public preview on both computers. The mod uses a hosted relay. No port forwarding or VPN is needed.

| Platform | Status |
| --- | --- |
| Windows PC, Steam game build | Primary target. Native Windows verification pending |
| Linux running the Windows game through Wine | Previous development build tested with two clients. Public preview pending full gameplay testing |
| Native Linux, macOS, consoles, other game versions | Unsupported in this release |

## Install

1. Close the game and back up your saves. Install the dependencies with [Lumafly](https://github.com/TheMulhima/Lumafly). Confirm the game version first.
2. Download **Nailmates-0.21.0.zip** from [Releases](https://github.com/zeotyx/Nailmates/releases/tag/v0.21.0). GitHub’s automatic source archives are for developers.
3. In Steam, open Hollow Knight → Manage → Browse local files. Open `hollow_knight_Data/Managed/Mods`.
4. Extract the **SharedBoss** folder there. The final path is `Mods/SharedBoss/SharedBoss.dll`. Move old copies outside Mods first. SharedBoss is the original internal name.
5. Launch the game, load a save and pause. If the panel is missing, check the folder depth and confirm both dependencies are enabled.

To uninstall, close the game and remove the SharedBoss folder. Keep your backups if you used progress sharing.

## Meet in game

**Host** — Choose a distinct player name, select **Host Game**, name the room and press **Host**. Click the room code to copy it. Private rooms stay out of the directory. Listed rooms can be found by anyone using this relay.

**Guest** — Choose **Join Game**, enter the code and select **Join**. If the host set a password, enter it under Name / Password first. Use a disposable room password. The relay processes room credentials and game traffic. Anyone with access to a room can see its multiplayer activity.

Open **F12 → Party** for chat and optional automatic gesture acceptance. Visit **Room rules** to change rescue time, team strikes and healing. Use the map to find your partner. When eligible, confirm travel twice, then close the map. The default cost is 50 Geo on landing. Travel can bypass progression. Sharing progress can permanently change a save.

<div align="center">
<img src="docs/images/party.png" width="44%" alt="Party settings">
<img src="docs/images/rules.png" width="44%" alt="Host room rules">
</div>

## Default controls

| Key | Action |
| --- | --- |
| F1 / F2 / F3 / F4 | Wave / bow / laugh / heart |
| F5 | Sit. Rest together to heal when enabled |
| F6 / 7 / 8 | Hug / hold hands / carry a downed partner |
| 9 / 0 | Toggle photo mode / capture a photo |
| F12 | Companion menu and controls |

Use the number row. Stand close together outside combat and press the same action on both clients within nine seconds. Repeat to release. Carrying does not pause the downed timer. Put your partner down on safe ground and stay close to revive.

## Preview limits

Boss synchronization is experimental. Report the arena, phase and which player saw the problem in [Issues](https://github.com/zeotyx/Nailmates/issues). The public build includes the normal Knight only. Earlier private builds use a different relay. The public relay limits sessions to four hours. Rehost if a room closes.

[Build from source](CONTRIBUTING.md) · [License](LICENSE) · [Credits](CREDITS.md)

Unofficial fan project. Hollow Knight belongs to Team Cherry.
