## 0.24.1 • Automatic campaign reconnect

Update both players to 0.24.1. Choose **Multiplayer → Continue** for your existing paired slots. Host or join as usual and meet in the same room outside combat. Paired campaigns reconnect automatically. New partners only need to choose **F12 → Campaign → Pair campaigns** once on both computers.

Returning to the title through the game menu requests a checkpoint on both computers and waits up to five seconds for confirmation. Boss fights, transitions, forced exits and lost connections can prevent a paired save. Keep independent backups.

Two Wine clients verified automatic reconnection, separate Geo after restart and matching checkpoints when either player quit first. Simultaneous exits and native Windows gameplay remain unverified.

## 0.24.0 • Linked campaigns

Choose **Multiplayer** on the title screen. On each PC, copy a normal save into an empty slot and continue that campaign. Host or join, meet in the same room outside combat, then both choose **F12 → Campaign → Link progression + auto backups**. Link again each session. A linked slot remembers its partner. Use a separate campaign for another pairing.

The merge keeps supported movement abilities, spells, nail arts, boss and Dreamer milestones, station access, doors, shortcuts and selected NPC introductions. Geo, collectibles, consumables, benches, branching quest decisions and individual scene objects remain local. Re-enter a room to refresh its state. This preview does not synchronize every quest or scripted scene.

Before leaving, meet outside combat, choose **Save checkpoint together** and confirm the same **Matched** timestamp on both computers. Multiplayer can recover an unreadable campaign from verified local checkpoints. Progress after the last good save can be lost. Back up your entire save directory before upgrading. Keep session files private.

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

## 0.22.3 • Absolute Radiance nail timing

Install 0.22.3 on both computers. Both players now see Radiance’s nails and their hitboxes on a shared timeline, 175 ms behind the host simulation. Movement and input stay immediate. Each nail takes 10 bytes per snapshot, down from 14. Leaving the shared arena restores local behavior.

This preview targets nail volleys in GG_Radiance. Other attacks use their existing synchronization. Network jitter, clock differences and frame timing can still cause mismatches. The public download includes the normal Knight.

[Frame comparison and test limits](https://github.com/zeotyx/Nailmates/blob/main/VERIFICATION-0.22.md)

## 0.22.2 • Absolute Radiance co-op

Update both players together for timestamped nail volleys, synchronized hitbox flags and motion prediction for fallback projectiles. Hall of Gods partners follow the same statue ending and return to the workshop after the Attuned clear. The public installer includes the normal Knight. Linux setup preserves unknown private builds.

[Frame comparison and test limits](https://github.com/zeotyx/Nailmates/blob/main/VERIFICATION-0.22.md)
## 0.22.1 • Absolute Radiance

- The host runs the encounter’s own phase checks when synchronized damage crosses a threshold. Guests receive reliable phase updates and host HP corrections.
- Updated the fallback projectile pool and removed unnecessary repair requests when a fallback is already active. Stale projectile positions are discarded when a binding expires.
- Linux setup recognizes the 0.22.0 public DLL. Both players should update together. Use test saves for experimental boss fights.

[Two-client test results](https://github.com/zeotyx/Nailmates/blob/main/VERIFICATION-0.22.md)
## 0.22.0 • Co-op preview

- Rehost or rejoin a campaign from its save. Both players need an empty slot to create a campaign. The game uses each player's own saved respawn point. A local session file stores the private room code. Keep that file private. The host should rehost first.
- Allow paired checkpoints per session. Guests opt in under Campaign. Compare timestamps before restoring into empty slots. Keep independent backups. Door sharing is optional and can permanently unlock shortcuts.
- Send Geo with confirmation, follow a Stag invitation using paid travel or decline it. Avoid changing saves while waiting for a receipt.
- Try readiness in Godhome, recovery snapshots, ordinary enemy synchronization in Crossroads_01 and practice in No Eyes and Absolute Radiance. Practice and boss synchronization remain experimental.
- Open F12 for controls, display, connection and session settings. Hold Tab for gestures. Try B for piggyback or N to rest together.
- Windows setup bundles 0.22.0. Linux setup recognizes the two earlier public DLLs and keeps unknown custom builds. If setup reports a custom build, check the installed version before joining.

See [the verification report](https://github.com/zeotyx/Nailmates/blob/main/VERIFICATION-0.22.md) for the scope of the two-client checks.
## 0.21.1 — Installer preview

Restore and reinstall, save snapshots, version selection, optional 0.21.x updates, download progress, diagnostics, relay health, game launch, English and Czech controls, and an animated header with a motion toggle.

# Release history

## Installer revision 3

Added the Steam version guide and a retry button. Both Wine clients joined one public relay room and synchronized handholding. Repeated installation left files unchanged.

## Installer revision 2

Setup now checks existing installations before downloading. Identical installations finish immediately. Duplicate and disabled copies block installation. Replacing a different mod version requires approval. The gameplay DLL is unchanged.

## 0.21.0 • First public preview

- Hosted two-player rooms with codes, optional passwords and a public directory.
- Shared boss damage, partner HUD, revives, map travel and paired gestures.
- Faster updates during movement and carrying. Outgoing relay traffic no longer waits for a fixed 20 ms timer.
- Larger serif text, silver menus, configurable room rules and nail colors.
- Windows installer downloads and verifies all dependencies. The optional mod-only ZIP requires preinstalled dependencies. Both include the default Knight.

The installer passed a clean mock installation, rollback, repair, backup and incompatible-version checks under Mono. All 12 DLLs matched reference files. The public client compiled and the hosted endpoint passed a two-way message check. Earlier development builds ran under Wine. Full gameplay verification of this public package is pending.
