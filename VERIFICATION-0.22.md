# 0.22.3 • Absolute Radiance nail volleys

Two Wine clients shared a relay room on one Linux computer. The host ran the private build and the guest ran the public DLL. Both used disposable profiles. The host now buffers nails for 175 ms and both clients interpolate their visible projectiles and trigger shapes from those snapshots. Original nails continue simulating on the host.

| Measurement | 0.22.2 | 0.22.3 |
|---|---:|---:|
| Tracked IDs present on both clients | 70/70 | 70/70 |
| Active frames with identical ID sets | 84.2% | 98.51% |
| Active frames with identical IDs and every distance ≤ 0.1 units | 34.0% | 96.19% |
| Median distance in game units | 0.090 | 0.020 |
| 95th percentile distance | 0.877 | 0.082 |
| Collider state disagreement | 1.96% | 0.0504% |

The probe sampled transforms and component flags at the end of each rendered frame. It counted native host nail IDs separately from visible replicas. Each guest frame was paired with its closest host UTC timestamp without lag correction. Median timestamp separation was 1 ms. Pairs with neither client showing tracked hazards were excluded. The two versions were tested in separate runs with different attack patterns.

Of 7,458 active pairs, 7,347 had the same IDs and 7,174 passed the full position check. Of 259,671 matched observations, 251,476 were within 0.1 units. The largest error was 2.272 units. Both renderers were enabled for every matched observation. Trigger states differed 131 times, including 79 enabled only on the guest.

This measures tracked nails in the Attuned statue fight. It does not establish pixel accuracy, actual damage, accuracy on independent computer clocks or coverage of every boss attack. The probe used protected heroes, assisted positioning, scripted damage thresholds, nail strikes and automated dialogue. The existing SetupHeroRefs loading exception was still logged.

The probe captured 30,737 host frames and 30,025 guest frames without frame-number gaps. Both clients recorded the final kill, returned to the workshop and retained the Attuned clear after restarting. Geo stayed unchanged.

# 0.22.2 • Absolute Radiance

Two Wine clients on one Linux computer used the relay with separate disposable profiles. The host used the private skin build. The guest DLL matched the public package. Both started without the Attuned clear. The test used the Hall of Gods statue challenge handler, scripted damage thresholds, assisted positioning and nail attacks. The probe advanced dialogue with CONVO_FINISH. It did not write the completion flag.

Both clients followed Statue Death 1 and 2, triggered boss death and completion, and returned to GG_Workshop with the tier 1 clear. Both explicitly saved and retained that clear after restarting. Geo stayed unchanged. Normal dialogue input, Steam achievements, other tiers and Pantheon endings were outside this test. The existing SetupHeroRefs loading exception was still logged.

| Metric | 0.22.1 | 0.22.2 |
|---|---:|---:|
| IDs observed by both | 80/80 | 70/70 |
| Active frame pairs with identical ID sets | 54.2% | 84.2% |
| Same IDs and every position within 0.1 units | 1.8% | 34.0% |
| Median position difference in game units | 1.213 | 0.090 |
| 95th percentile difference | 2.500 | 0.877 |

The new run recorded 32,446 host and 32,035 guest frames without frame number gaps. Each guest frame was matched to the closest host timestamp, with a median separation of 1 ms. The comparison excluded frames with no tracked hazards on either side. Of 5,764 active pairs, 4,854 had identical IDs. Of 170,560 matched projectile observations, 3,344 differed in collider state, including five active on the guest alone. All matching observations had enabled renderers. These are transform and component measurements, not pixel or damage tests. Spawns and expirations still differ on some frames. Separate runs can have different attacks and latency.

# 0.22.1 • Absolute Radiance

Two Wine clients shared a relay room on one Linux computer. The host used the private skin build and the guest used the public DLL. Test saves were isolated. The probe changed the boss HP on the host for the encounter and sampled the guest and host controllers approximately every 200 ms.

| Host boss HP | Observed on both clients |
|---|---|
| 3000 | Idle 1 |
| 2500 | Idle 2 |
| 2100 | Set Phase 3, Rage1 Start and Idle 3 |
| 1800 | Stun 1, Tendrils1, Idle 4 and Arena 2 Idle |
| 1050 | Set Ascend, Ascend Tele, Plat Setup and Ascend Cast |

Before the patch, scripted HP reductions down to 600 left the phase controller in Idle 1. This test ends during ascent. It does not cover the final kill, rewards, every attack sequence or a normal playthrough.

The older 66/70 measurement excluded fallback objects. Counting active fallbacks with enabled renderers and colliders gave 70/70 in a fresh baseline run. The patched run matched 80/80 distinct sampled host IDs at least once on the guest. Of those, 70 used a fallback at some point. Samples were taken about every 40 ms. This cannot identify the original four objects retroactively or establish identical paths, collisions or lifetimes. The existing game loading exception described below also appeared in this run.

Both installer payloads matched the public build. Upgrade checks used an isolated 0.22.0 fixture, Windows setup under Mono and Linux setup in a temporary data directory.

# Nailmates 0.22.0 preview • two-client checks

The first two batches follow ROADMAP.md in order. I picked 21–30 for accessibility, recovery and session management. File checks and compilation preceded gameplay. Tests span the initial preview and follow-up revisions. The two Wine clients ran on one Linux computer with disposable profiles and the same public-skin build. These tests use a relay room and a scripted probe calling game and mod methods. A successful state check does not prove a physical input works or that two screens match frame by frame.

| # | Feature | Evidence and limitations |
|---|---|---|
|1|Arena readiness|Both waited in Godhome No Eyes and entered combat after ready. Story arenas and late arrivals remain unverified.|
|2|Fight repair|Guest requested repair and reported caught up. No deliberately corrupted phase was tested.|
|3|Rejoin|Forced retry returned the guest to the active No Eyes fight in six seconds. No phase-change interruption tested.|
|4|Smoothing|Filtered position settled to the remote coordinates. Jitter reduction and teleport boundaries were not measured.|
|5|Hazards|Guest tracked eight in No Eyes. Both entered active Absolute Radiance combat. Guest tracked 48 then 16 hazards. Fight detection differed at one sample. See paired position samples below. Exact spawn and expiry parity remains unverified.|
|6|Diagnostics|Guest reported 169 ms current, 171 ms p95 and 90 ms packet age in one sample.|
|7|Settings|Captured the new sidebar and separate Controls and Display pages at a small window size.|
|8|Context prompts|Captured bindings in play. All cost and cooldown combinations remain unchecked.|
|9|Rebinding|Injected JoystickButton5 and rejected a duplicate. Undo restored the previous pad binding and resetting returned to F1. Physical controller inputs remain untested.|
|10|Gesture wheel|Rendered with a forced selection. Both clients reported heart 3 locally and remotely after a synchronized release call. Physical pointer and stick release still need testing.|
|11|Campaigns|Each client copied slot 2 into empty slot 1 and loaded TestRun. Naming is local.|
|12|Backup rotation|Both reported matching checkpoint 20261220155045382. Restores matched the checkpoint files and loaded from slot 3. Both reported five retained backups. The consent check blocked a guest backup by default and matched 20261220161139617 after consent. Restore is manual per machine.|
|13|Resume|Restored profiles reconnected via a fresh invite. A follow-up test used Rehost and Rejoin with a stored room code and loaded TestRun on both clients without entering a code. Respawns follow the saved game. A shared safe point is not enforced.|
|14|Geo gift|A 25 Geo transfer changed 500 each to 475 and 525. An intentional duplicate delivery credited only once. Crash recovery remains unverified.|
|15|Doors and switches|Two flags replicated, including openedCityGate. Only selected flags are covered. Physical re-entry remains unchecked.|
|16|Stag travel|Simulated a station change from -1 to 4. Guest accepted through Journey, reached the host from another room and paid exactly 50 Geo. No actual Stag cutscene or hardware click tested.|
|17|Ordinary enemies|Five tracked in Crossroads. Crawler 1 changed from 8 to 7 HP on both clients. Both reported the same Crawler dead after a host kill. Limited to Crossroads_01.|
|18|Piggyback|After an unsuccessful initial attempt, the coordinated run showed a living rider 1.3 units above the carrier. Dismount safety needs more testing.|
|19|Rest together|Coordinated run reached pose 5 and sleep on both. Both woke after separation. Damage wake remains unverified.|
|20|Practice|Both reported setting and restoring the same practice vote in No Eyes. Scope limited to No Eyes and Absolute Radiance. Reward suppression and full scripted phase resets remain unverified.|
|21|Text scale|Captured 115%. Other sizes need clipping checks.|
|22|High contrast|Captured enabled state. No contrast measurements.|
|23|Reduced motion|Setting persisted in preference checks. Applies to selected effects only.|
|24|Hide partner HUD|Set on both clients and captured the result.|
|25|HUD placement|Left and bottom placements exercised. No exhaustive resolution matrix.|
|26|Room rules|Host serialized six values and both reported revive 4. After restart the global setting persisted at 4 and the campaign restored its own setting of 2. Every preset combination remains unverified.|
|27|Recent partners|Each recorded the other. Four-entry eviction untested.|
|28|Version warning|Injected 0.21.1 into the version exchange. Both recorded it. Actual mixed builds untested.|
|29|Reconnect countdown|Captured the guest countdown at three seconds on attempt one of five.|
|30|Session stats|Injected three damage credits and a joint strike. Host recorded three damage and both recorded one combo. Full fight totals remain unverified.|

A game-side NullReferenceException in GameManager.SetupHeroRefs appeared during loading. Gameplay continued. During earlier preview testing a guest process was killed on a repeat No Eyes test after rotation checks. The cause is unknown. Subsequent paired runs continued. Use separate test saves.

## Installation checks

On an isolated 0.21.1 fixture the Windows setup code under Mono replaced the DLL, left a repeat installation unchanged and restored the old tree on uninstall. Linux setup upgraded the public build, verified the files on repeat, wrote a temporary desktop entry and preserved a separate custom build. The Linux fixture bypassed the running-game guard only for its disposable directory while gameplay tests ran. Public packages exclude private skins, saves, room codes and the QA mod. Neither a physical Windows PC nor the native Linux game binary was exercised.

## Final private host and public guest run

Both clients retained the same five checkpoint IDs. The guest accepted paid travel from a simulated station change, ending with 450 Geo while the host kept 500. Both reported setting and restoring the No Eyes practice checkpoint and entering combat in Absolute Radiance.

The probe sampled active host hazards and matched guest objects approximately every 100 ms. For each matching ID it compared the nearest host sample within 70 ms. Median position differences in game units fell from 1.035 to 0.532 in No Eyes and from 1.562 to 0.650 in Absolute Radiance across separate runs. Different attack sequences and network conditions can affect the comparison. Final samples covered 20 of 20 host IDs in No Eyes and 66 of 70 in Absolute Radiance. These counts exclude fallback replicas and do not establish that every attack appeared or expired on time. Use this build as a preview.
