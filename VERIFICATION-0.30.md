# Nailmates 0.30 preview checks

Two copies of the Windows game ran through Wine on one Linux PC with separate test profiles. A probe used the mod's invitation and consent handlers, unlocked test statues and drove movement, hits, spells and callbacks. No installer was involved. These checks cover selected paths, not full playthroughs.

| Area | Observed on both clients |
| --- | --- |
| Appearance | One client matched the other's skin and effects. Both restored the same preset. The rendered menu and preview were captured. |
| Movement and spells | Native dash and double jump produced effect events. Fireball, Shriek and Dive spell states triggered effects. The sampled local and remote spell sprites had Crystal RGB values of 0.45, 0.86 and 1.00 at full intensity. Animation timing and native particle layers differed. |
| Downing and return | A forced knockdown and release produced the paired death and return effects on both screens. This does not cover a full save reload after death. At 0% partner intensity, the remote wing effect was suppressed while the sender still saw it. |
| Menu and HUD | Simulated controller focus and confirmation opened the effects pane on both clients after a focus reset fix. Back returned to the parent pane. Screens captured the HUD after a position offset. No physical gamepad was used. |
| Sharing | The guest saw a request. The host received inventory data after permission and cleared it on revocation. |
| Reconnection | After the probe closed the guest relay link, both clients showed a retry, returned to the Hall together and had inventory sharing off. |
| Hide and Seek | The host saw a dark screen during the countdown. Moving the guest to the host resulted in the same 12.47-second victory. |
| Treasure Hunt | The probe moved the host to each light. After fixing the guest's stale count both reported five lights and a 7.83-second victory. |
| Bodyguard | Controlled guest hits reduced the budget from three to zero on both clients and returned both to the Hall. |
| Survival Night | Both entered the same five arenas and recorded 17.45 seconds. The probe invoked boss-clear callbacks and suppressed incidental damage. This checks wave transitions and scoring only. |
| Practice | Both saw No Eyes at 190 HP. After the platform fix both reached Absolute Radiance's Set Ascend state at 1,100 HP and returned to the Hall. The probe ended practice deliberately. |

The initial spell signal missed native casts. The fix observes spell controller states, tints active player spell sprites and tracks detached fireballs. Double jump uses the game's jump handler. Radiance practice places each player on the upper platform during the abyss transition. This relies on the tested arena layout.

A test client crashed during overlapping Wine runs after the Radiance capture. The harness was changed to wait for old clients to exit. Subsequent cosmetic checks used fresh processes. A game startup exception in SetupHeroRefs also appeared before successful loads. Its cause is unresolved.


## Coverage limits

The checks ran in stages. The final rerun focused on reconnect and records. Spell checks were sequential with matching palettes. Simultaneous casts with different looks, a full death reload, a physical gamepad, native Windows interoperability, artificial jitter, combat retargeting and complete unassisted fights remain unverified. Temporary test clients shared the game assets, with separate mod directories and saves. No public installer was produced.
