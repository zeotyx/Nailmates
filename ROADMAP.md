# Nailmates • Play Hollow Knight together

See [0.23 test results](VERIFICATION-0.23.md) and [0.22 test results](VERIFICATION-0.22.md) for implemented scope and remaining checks. See the [changelog](CHANGELOG.md) for release notes.

## What we want

We want to explore independently, meet up easily and see the same fight on both screens. If one of us enters a boss room first, the other should have time to arrive. If the connection drops, getting back into the fight should be simple.

Keep our wallets, collections and bench choices individual. Let us send each other gifts deliberately. Give our multiplayer adventure its own save, with a way back if something goes wrong. Make it easy to see what we can do together, especially in combat. Keep the silver ornament, give the menus room to breathe and let us play without memorizing shortcuts.

## 0.32.0 • Benchside

Local preview on `codex/nailmates-0.32`. Both players need the same mod version.

- Select Multiplayer → a shared journey → Open lobby. Once the save loads, host a private or listed room, join by code, or resume a saved room. No room starts until you choose one.
- Open the companion menu with F12 or F11. The four categories stay centered. Widescreen menus place the actions on the left and the party on the right. Windows below 840 pixels wide or a 1.52 aspect ratio use a centered layout.
- Party includes the lobby, friends, travel, shared photos and teamwork. The lobby wardrobe shortcut returns to the lobby.
- Adventure includes campaign management, the journey, boss records, challenges and the local album. Use Adventure → Challenges → Godhome for trials.
- Appearance includes the wardrobe, nail and Soul effects, titles and gestures. Skin previews use upright portraits from the skin sheets.
- Settings → Display and privacy separates partner mask placement from sharing inventory. Experimental modifiers stay under Settings → Experiments.
- No installer or public release for this branch. Hardware controller, large text and narrow-window testing remain open.

## 0.31.0 • Together in Hallownest

Local preview on `codex/nailmates-0.31`. Use matching builds. Gameplay verification is pending.

- Open **Party → Together** to assign eight wheel slots from 18 actions. Running hugs and walking require manual acceptance. Other paired gestures include forehead touch, shoulder nap, duet, nail tap and celebration.
- Both players can enable shared photos for the session and open their cameras. The shutter starts a countdown after acknowledgment. Each PC captures its own view locally. No image is transmitted.
- Memories lists ten recent entries per active campaign, including discoveries, first arena clears, portraits and twin seals. Open the existing album for pictures.
- Twin seals requires both players to opt in on level ground in a linked campaign. Stand on opposite marks for 1.5 seconds to record a memory.
- Teamwork adds a falling-partner boost, a brief rescue ward and a comfort prompt. Idle facing can be switched off.
- Optional reconnect recovery checks the same save, partner, room and nearby terrain. It skips moving players, long gaps and boss fights. It never loads another save.
- Challenge targeting considers recent hits. Concurrent fireballs use proximity to estimate their caster.

Before release, check both roles with latency, interrupted photos, wheel navigation, scene changes, reconnect safety and concurrent spell colors. The playable sanctuary and extra minigames remain deferred.

## Status through 0.30.0

The numbered research sections below describe the original goals. Older menu paths and manual pairing steps are historical. The current menu opens with F12 and groups tools under Party, Adventure, Appearance and Settings.

| Version | Implemented scope | Evidence and limits |
| --- | --- | --- |
| 0.24.1 | Paired campaign slots reconnect automatically. Returning to the title requests a matched checkpoint. | [Two Wine clients](CHANGELOG.md) covered each player exiting first. Simultaneous exits and native Windows remain unverified. |
| 0.25 | Partner summaries, field notes, battle records, keepsakes, paired poses and campaign recovery improvements. | Implemented. Recovery still depends on a valid local checkpoint. |
| 0.26 | Companions, lifts and catches, paired gestures, friendly duels, boss bingo, victory album, shared dream challenges and map batching. | [Playtest scope](PLAYTEST-0.26.md). Dream invitations cover selected Godhome fights. Duo difficulty covers three bosses. |
| 0.26.1 | Multiplayer below Start Game, four menu categories and direct navigation. | Two Wine clients opened all 26 sections and changed skins. Individual actions inside each section still need coverage. |
| 0.27 | Lobby with equipped skins and ready states, campaign summaries, reconnect retries, compass, bench poses, head pats, cuddles, encounter introductions, discovery notices, photo controls and optional patch updates. | Compiled and installed locally. Gameplay, reconnect timing, update installation and rollback remain unverified. |

### What remains

- **Partial** • NPC introductions and selected world flags sync. Branching decisions stay local. Stag invitations and Geo gifts already exist. Keep wallets, bench choices and collectibles individual.
- **Partial** • Controller navigation, synchronized gestures, HUD options, network smoothing and fight recovery exist. Measure them under jitter and on native Windows before release.
- **0.28.0 local preview** • Code compiled and inspected only. No gameplay or two-client verification yet. Both players need the same version.

### 0.28 controls and limits

| Feature | How it works |
| --- | --- |
| NPC progress | Linked campaigns share 16 non-branching conversation and encounter flags for Quirrel, Tiso and Bretta. Re-enter the room to refresh. |
| Story decisions | Adventure → Story offers an existing Nailsmith outcome. The other player must be undecided at the cliff, accept and complete a backup. Local story events remain under game control. |
| Collectible gifts | Adventure → Gifts offers a copy of an owned relic. The recipient can accept each of the four types once per save. Grub rescue credit stays local. |
| Flower and kiss | J offers a cosmetic flower. K blows a kiss. Both actions are also under Party → Gestures and can be rebound in Settings → Controls. |
| Parries and protective dashes | With team strikes enabled, a nearby slash or dash can guard one partner hit. The guard has a two-second cooldown. |
| Combined spells | Hit the same recognized boss with spells within 0.85 seconds for up to 12 extra damage. |
| Dream Nail rescue | Hold Dream Nail within five units of a downed partner for 0.85 seconds. |
| Shade recovery | Both players enable Party → Teamwork in the same linked campaign room. Slash near the partner's Shade marker. The owner's game handles the payout. |

### 0.30.0 • Echoes of Hallownest

Branch preview. Use matching 0.30 builds on both PCs. Two Wine clients on Linux exercised the preview using private test profiles. See [0.30 checks](VERIFICATION-0.30.md) for what was automated and what remains. No installer release.

**Appearance → Soul effects** keeps the four main categories. The skin preview shows the selected palette and wing motif. Choose Original to leave an effect off. Crystal, Dream, Ember, Void, Petal and Nail RGB are available for each effect.

| Feature | Scope |
|---|---|
| Spell colors | Tint recognized player spell sprites and add cast particles. Detached fireballs use the last observed caster when they appear. |
| Dash trails | Tapered streaks and fading particles follow a dash. |
| Wing styles | Feather and crystal overlays on double jump. |
| Death and return | Outward and inward bursts on death, downing, revive and return. |
| Matching looks | Three existing slots now save effects too. Match partner copies a compatible look once. |

**Adventure → Godhome** requires two challenge copies, a meeting in the Hall of Gods and an accepted invitation. Experimental combat modifiers still require both players to opt in. Hall games exclude custom modifiers.

| Feature | Scope |
|---|---|
| Phase practice | Advance through the Radiance controller's native checks toward the climb. No Eyes starts at one third health. Setup times out after 75 seconds. |
| Hide and Seek | The host waits behind a dark screen for 12 seconds, then has 60 seconds to approach the guest. Choose a Hall radius of 20, 40 or 60 units. |
| Treasure Hunt | Find five statue lights together within 90 seconds and the agreed Hall radius. Start close to a group of statues. |
| Bodyguard | The guest has a three-point damage budget for one selected boss. The host protects them. |
| Survival Night | Five boss waves drawn from unlocked statues with rising health. Short lists repeat. |

**Other improvements** include per-boss attempts, clears and standard best times, distance-based retargeting on compatible boss controllers, smoother small position corrections under jitter and fewer cosmetic updates in fights. Cosmetic events are best effort and can drop on slow links. This does not change relay queue priority. Reconnection shows the current attempt and retries stalled relay setup.

The menus use larger lettering, silver dividers, animated lights and the game's mapped navigation actions. **Settings → HUD and privacy** moves the partner masks and lets players request a session-only view of Geo, grubs, essence and keys. Requests never grant permission automatically. Set partner effect intensity under Soul effects.

**Before release** check full combat clears, concurrent spells with different palettes, hardware controller input, role changes, reconnects and network jitter. Check native Windows interoperability and the remaining phase and HUD edge cases in [0.30 checks](VERIFICATION-0.30.md).

### 0.29.0 • Godhome trials preview

Both players should use the same 0.29.0 branch build. No new installer release.

1. Choose **Multiplayer**, select a campaign and **Copy to a free challenge slot** on each PC. Keep the originals. The copy needs a free slot, normal mode and access to Godhome. Campaign linking is disabled on challenge copies.
2. Load those copies, connect and meet in the Hall of Gods. Open **Adventure → Godhome**. The host chooses a trial and invites the partner, who reviews the order and rules before accepting. Matching unlocked statue lists are recommended.
3. After the run, both players can vote to retry the same route. Results show personal and duo records per route and rules.

| Trial | Rules |
|---|---|
| Duo Pantheon | Practice the unlocked statue fights from a loaded sequence. If none are available, use unlocked fights from the first Pantheon. Skips rest rooms, bindings and official completion rewards. |
| Boss rush | Arrange up to eight fights, including repeats. |
| Shuffled five | The host draws up to five unlocked fights for both players. |
| Endless | Repeat the draw until defeat. Health on recognized bosses increases by 15% per wave up to 4× before experimental scaling. Normal rescue and bleed-out apply. |
| One mask | A single unblocked hit ends the run for both players. |
| Shared masks | A separate HUD counter combines maximum masks. Hits drain the pool and healing is disabled. |
| Soul Link | Each hit also wounds the partner. The three-second introduction protects both players. Overlapping hits share a 0.65-second cooldown. |
| Against the clock | Clear one fight within the host's 90-second countdown. |

**Experimental only** — Both players must enable **Settings → Experiments → Custom modifiers** after connecting. Only then can the host change boss health (1.5×), incoming damage (2×), healing or revives in the challenge menu. Invitations lock the rules. Disconnecting clears consent. Normal rooms have no modifier controls.

The trial HUD uses silver ornaments and a fading boss title with reduced-motion support. Each stage waits for both scene arrivals and both clears. Two Wine clients on Linux ran the first ten-fight practice circuit, a two-fight rush, a shuffled five and a timed victory. Both recorded matching results. Endless reached wave two and recorded one clear on forced defeat. One mask ended on a single hit and shared masks fell from ten to nine on both clients.

Soul Link with double damage kept both players at five masks during entry. A guest hit took both to three and a later host hit took both to one. After both voted to retry, simultaneous hits counted once on both clients.

These checks used disposable profiles, test unlocks, controlled hits and scripted boss-clear callbacks. They cover transitions and scoring. Full combat clears, every circuit, the 90-second timeout and native Windows play still need verification.

### Longer term

- **Later** • Additional Godhome phases, transport-level traffic prioritization and the remaining optional modes. A walkable lobby is a separate idea.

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

## 0.23 Adventure

Open the co-op menu with F12 or your assigned Menu key. Choose **Adventure** and use the arrows to switch pages. Close the menu to save preferences. Both players need 0.23 for the new multiplayer features.

| Addition | Where to use it |
|---|---|
| 1. Character presets | Appearance saves three looks per device. Applying a look restores skin, name color, effects, title and nail settings. It turns off Match host. |
| 2. Player titles | Appearance adds a title above your Knight and sends it to your partner. Choose None to remove it. |
| 3. Custom nail color | Nail color has RGB sliders, a color preview and an optional cycle. Reduced motion keeps the tint static. |
| 4. Partner HUD scaling | Party changes the partner panel to 85%, 100%, 115% or 130%. |
| 5. Animated masks | Partner masks pulse briefly on a health change. Reduced motion disables the pulse. |
| 6. Inventory sharing | Party offers a read-only summary of Geo, grubs, essence and Simple Keys. Sharing starts off and ends when you leave. |
| 7. Session history | History stores the five most recent session summaries locally. You can clear the list. |
| 8. Timed challenges | Godhome sets a personal goal for the next arena. Going over the limit has no penalty. |
| 9. Boss records | Godhome shows your last arena, elapsed time, best time and clear count. Records are local and grouped by arena across difficulties. |
| 10. Victory screenshots | Godhome can capture the game when the boss death event fires. This starts off. |

Victory photos save a recent fight frame under Nailmates/Victories in your save directory.

## My 20 picks for 0.22

Priority order, not a promise that all 20 fit one release. Start with 1–6. Build 7–10 alongside them so the improvements are visible and easy to test.

| Rank | Feature | What counts as working |
|---:|---|---|
| 1 | Wait at boss entrances | Both players see who is ready. Crossing first cannot trap the other outside. |
| 2 | Automatic fight repair | Detect a phase or projectile mismatch and restore the host’s live fight without restarting it. |
| 3 | Rejoin a fight | Reconnect during a phase change with the right HP, hazards and arena state. |
| 4 | Smooth remote movement | Reduce jitter without delaying local input or sliding through teleports. |
| 5 | Projectile timing | Both players see the same spawn, path and disappearance in No Eyes and Absolute Radiance. |
| 6 | Connection diagnostics | Show current latency, typical spikes and time since the last update on demand. |
| 7 | Spacious settings | Give Controls, Combat and Room rules dedicated pages with readable descriptions. |
| 8 | Contextual action prompts | Show only useful actions, their current bindings and the cost or cooldown. |
| 9 | Rebind every action | Keyboard and controller capture, conflict detection, undo and reset per action. |
| 10 | Radial emote wheel | Hold, point and release to perform a paired or solo action. |
| 11 | Multiplayer profiles | Create a named campaign together and keep both solo saves separate. |
| 12 | Rotating backups | Preview and restore a matched pair of saves from a known checkpoint. |
| 13 | Resume adventure | Return to the last agreed safe point with the same partner and room rules. |
| 14 | Send Geo | Choose an amount, confirm and deliver it once, even after a retry. |
| 15 | Shared doors and switches | Both see the same shortcut open, including after leaving and returning. |
| 16 | Optional Stag invitations | Accept, decline or ignore a destination without interrupting solo travel. |
| 17 | Ordinary enemy sync | Begin with one Crossroads room. Both see the same targets, health and deaths. |
| 18 | Piggyback | Carry a willing, living partner. Either player can safely end the ride. |
| 19 | Cuddle and sleep | Sit close, lean together and drift off. Movement or damage wakes you. |
| 20 | Duo phase practice | Both select the same Godhome checkpoint and retry it without story rewards. |

## 1 • Networking research and engineering plan

### What 0.21 tells us

The [relay client](src/Link.cs) sends local UDP traffic through a WebSocket. The [player update loop](src/Coop.cs) already sends health changes promptly and uses faster intervals for movement and carrying. The [combat code](src/SharedBoss.cs) already projects position along velocity for up to 60 ms and ignores corrections older than 110 ms. The next step is to measure where a prediction goes wrong.

The following are 20 once-per-second HUD samples per client per build, collected on one PC with two Wine clients. Repeated HUD values are possible. These are short observations, not independent Internet benchmarks.

| Build | Host median / maximum | Guest median / maximum |
|---|---:|---:|
| 0.20 host · guest | 173 / 206 ms | 171 / 218 ms |
| 0.21 host · guest | 164 / 337 ms | 146.5 / 201 ms |

The host saw a larger spike despite a lower median. Measure the slowest moments as well as the typical ones. A smoother remote character can still be displaying older information.

### Ten investigations

1. **Adaptive interpolation.** Stamp updates with a host tick and sequence number. Keep a short history of remote poses. Render between the last two suitable samples. Grow the delay only when the buffer runs dry, shrink it slowly, and clear it at doors, teleports and phase cuts. Keep the local character responsive. Compare visible jumps and added delay side by side. [Snapshot interpolation](https://gafferongames.com/post/snapshot_interpolation/) and [entity interpolation](https://www.gabrielgambetta.com/entity-interpolation.html) explain the tradeoff.
2. **Projectile prediction.** Give every spawn a fight ID and unique generation so a reused projectile cannot inherit an old trajectory. Send spawn time, origin, motion type and despawn. Predict simple straight flight for a bounded time. Correct homing attacks from the host and use explicit events for beams, telegraphs, collisions and scripted transitions. Check No Eyes spirits separately from Radiance orbs, beams, swords and climbing. [Fiedler’s collision examples](https://gafferongames.com/post/snapshot_interpolation/) show why velocity alone fails on abrupt changes.
3. **Automatic repair.** Compare compact summaries of the same host tick, including arena, phase, HP and live hazard IDs. On persistent disagreement, request missing entities, then a complete fight snapshot if needed. Apply it as one update and discard earlier events. Never award drops or advance a quest during repair. Test a deliberately missed despawn, repeated death and a skipped phase. [Authoritative reconciliation](https://www.gabrielgambetta.com/client-side-prediction-server-reconciliation.html) provides a model for separating confirmed and pending changes.
4. **Delta compression.** Measure bytes per message class first. Separate rarely changing rules and progress from frequent coordinates. Encode changes against an acknowledged baseline, send periodic full snapshots and request a replacement if the base is absent. Compare bytes, allocations and decode time during a projectile burst. [Snapshot compression](https://gafferongames.com/post/snapshot_compression/) explains the baseline requirement.
5. **Spike protection.** Coalesce stale position samples before sending. Bound pending work and preserve one-time events. During a stall, stop projecting beyond the prediction limit, show a subtle reconnect indicator and repair before resuming. WebSocket traffic travels over TCP, so queued data can delay newer traffic. [RFC 6455](https://www.rfc-editor.org/info/rfc6455/) and [MDN’s queue explanation](https://developer.mozilla.org/en-US/docs/Web/API/WebSocket/bufferedAmount) motivate measuring our own queue before the socket.
6. **Diagnostics.** Record actual ping replies, median and 95th percentile round-trip time, arrival variation, update age, queued bytes, corrections and frame time. Count missing application updates separately from intentional coalescing. A gap on this relay does not establish physical packet loss. Use [RFC 3550’s timing definitions](https://datatracker.ietf.org/doc/html/rfc3550#section-6.4.1) as a measurement reference. Keep raw room codes, passwords and chat out of exports.
7. **Reconnect.** Retain a short-lived participant slot and distinguish a dropped connection from leaving voluntarily. Check the same campaign and fight generation, load a fresh snapshot, then replay newer confirmed events once. If the host ended the room, offer campaign resume at a safe checkpoint. [Session lifecycle reference](https://docs.unity.com/en-us/mps-sdk/session-states). This is a design reference, not a new service dependency.
8. **Ordinary enemies.** Assign host IDs at room entry and at each spawn. Send aggro, movement, damage, death and respawn. Keep loot personal. Test two identical enemies crossing paths, a player leaving the room, and a late join after a kill. [MonsterSync](https://github.com/zamirax/MonsterSyncHKMP) documents enemy sync and sub-phase limitations. [A player report](https://www.reddit.com/r/HollowKnight/comments/1vzylo1/struggling_with_the_hkmp_boss_sync/) illustrates why shared HP alone is insufficient.
9. **Traffic priority.** Reserve capacity for hits, revives, transitions, spawns and despawns. Next send nearby threats and movement. Defer cosmetics and distant idle entities, gradually increasing their priority to avoid starvation. Schedule before the WebSocket send. [State synchronization](https://gafferongames.com/post/state_synchronization/) describes a priority accumulator and a per-update budget.
10. **Adaptive performance.** Offer Auto, Stable and Responsive profiles. Use sustained queue growth, buffer underruns and frame time to adjust smoothing and cosmetic frequency. Require several stable seconds before switching back. Keep damage rules identical. Compare against a fixed profile under the same scripted conditions. [State synchronization](https://gafferongames.com/post/state_synchronization/) discusses adapting bandwidth as conditions change.

### Release tests

Run two isolated clients first, then two PCs on separate networks. Repeat identical movement, simultaneous attacks, mid-phase joins, portal crossings and reconnects. Include host and guest roles reversed. Record at least five minutes per condition and repeat three times. Try normal relay conditions, added delay, fluctuating delay and a two-second interruption. Separate simulated faults from real network results.

Compare median and p95 latency, frame time, visible corrections, stale hazards and recovery time. Record synchronized clips from both sides. Block release on duplicate rewards, lost gifts, a trapped partner, mismatched boss deaths or corrupted saves. Keep a manual repair button until automatic recovery has proved reliable.

## 2 • A shared adventure with individual choices

- **Gifts.** Each player keeps their Geo. Choose an amount and recipient, preview both balances and confirm. Use a unique receipt so retries cannot pay twice. No automatic split or shared wallet.
- **Collectibles and Grubs.** Treat these as deliberate gifts too. My proposed default is to offer a specific discovery for the partner to claim once while preserving the original rescue. A Grub is a world event, so transferring rescue credit needs a separate design decision before implementation. Preview effects on rewards and completion. Never silently merge collections.
- **World.** Share switches, doors and shortcuts within the multiplayer profile. Sync NPC quest stages. Show both players the consequence of an irreversible choice and wait for agreement. Handle conflicting choices before writing saves.
- **Benches and travel.** Keep benches, healing and respawn choices individual. Keep existing teleportation. A Stag invitation shows the destination and any cost. Declining or timing out leaves the other player in place.
- **Arena waiting is a priority.** Offer Wait for both, Start solo and Cancel at the threshold. Start the fight once both have loaded and are ready. If one disconnects, let the other wait or continue. Preserve the existing late-join option.
- **Dreams.** Invite the other player into dream sequences. Confirm readiness before scripted entrances and restore each player to a safe return point.
- **Campaigns.** Name a multiplayer profile and choose a new game or a copy of a solo save. Keep solo files isolated. Rotate matched backups before milestones, merges and upgrades. Resume from a shared checkpoint with a summary of the last session and saved rules.

[Asyncronus Hollow Knight](https://github.com/Muurrcc/AHK-asyncronus-hollow-knight) provides precedents for arena waiting and rotating backups. [ItemSync](https://github.com/Shadudev/HollowKnight.MultiWorld/blob/master/ItemSyncMod/README.md) provides a reference for persistent multiplayer pickups. Our transfers require an explicit choice.

## 3 • Animated interactions

Use visible body movement and synchronized timing. Support a clean start, loop, interruption and exit on both clients. Let either player cancel. Keep living carries separate from rescue carries. Use separate consent for movement and following.

- Head pats, cuddling, falling asleep, piggyback rides, forehead touches and high fives.
- Paired dances, flower gifts, comforting a downed partner and blowing kisses.
- Walking hand in hand with matched pace, bench cuddles without shared bench progress, follow partner, surprise hug invitations and victory celebrations.
- Original ideas include a tiny bow followed by a spin, tapping nails together before a fight, a sleepy shoulder lean and a two-player lantern walk.

## 4 • Co-op combat and controls

Combine spells within a timing window. Add partner parries, shared Focus, protective dashes, alternating combos, last stand, mask sacrifice, Dream Nail rescue, intelligent boss targeting, dynamic duo difficulty, shared Shade recovery and perfect-dodge effects.

Every active ability gets a keyboard and controller binding. Show the actual current binding beside the action only when useful. For example, show **[8] Carry** near a downed partner and the rescue countdown beside it. Show SOUL or mask costs before use. Passive effects get a short explanation in the Combat page. Avoid covering boss telegraphs. Let players hide hints independently.

## 5 • Godhome and challenges

Duo Pantheons, custom boss rushes, random bosses, phase practice, endless waves, one-mask runs, shared health, Soul Link damage, timed challenges, custom modifiers, boss statistics and instant retries. Start with Absolute Radiance climbing and No Eyes. Require matching checkpoints and both votes. Keep practice rewards and records separate from campaign progression. [GodseekerPlus](https://github.com/Clazex/HollowKnight.GodSeekerPlus) demonstrates targeted phase practice.

## 6 • Visuals and settings

Keep the silver ornaments and cool blue palette. Replace the cramped page carousel with a category list and one spacious content pane. On narrow windows, open one category at a time. Show four or five generously spaced rows, visible values, a preview and a short explanation of the selected option. Use ornament around the selected row. Add text scaling, high contrast, reduced motion and a controller focus indicator.

Add subtle floating particles, animated borders, soft transitions and selection sounds. Expand nail colors to RGB and gradients, colored spells, custom dash trails, wing styles, death and respawn effects, matching sets, live previews, nameplates, titles, animated partner masks, directional damage hints, personal map markers and unlockable cosmetics.

## 7 • Everyday improvements

Radial emote wheel, quick invite links, recent partners and favorites, version checks before joining, trusted one-click updates with rollback, saved server rules, HUD hiding, character presets, reconnect countdown, permission-based inventory viewing, shared objectives, adjustable HUD position and scale, full controller navigation, optional victory screenshots, session history and statistics. Expand existing 0.21 features where they already cover part of the idea.

## 8 • Optional game modes

Hide and Seek, Hunter and Prey, Geo Race, Randomizer Co-op, Hardcore Duo, Bodyguard, Treasure Hunt, Friendly Duel, Boss Bingo and Survival Night. Use separate rules and records per mode. Require explicit agreement for PvP and permanent consequences. Keep campaign profiles protected. [HKMP Prop Hunt](https://github.com/jngo102/HKMP.PropHunt) is a useful example of multiplayer minigames.
