# Linked campaigns • 0.24.1 preview

## Start and resume

Choose Multiplayer on the title screen. To start fresh, first create a normal save through Start Game. Each person needs one empty slot for a copy. Copy once, then use Continue on the same campaign each session. The slot numbers can differ. The host can rehost first and the guest can rejoin, or use a fresh invite. For a new pairing, meet outside combat and both choose Pair campaigns in F12 → Campaign. Returning pairs automatically link when they meet in the same room on matching builds. The first successful pairing binds these campaign identities. Use another copy for a different partner.

## Merge boundaries

The link exchanges [an explicit list of milestones](src/Campaign24.cs). It only turns flags on and only raises supported counters. The list covers 131 flags and five counters in the tested game build. These include traversal abilities, spells, nail arts, Dreamers, selected boss clears, stations, doors, switches, shortcuts, visited areas and selected NPC introductions. This is a union of supported unlocks across separate saves. Re-enter rooms for changes to appear.

Keep playing major quests together. Branching decisions, scene-local object states, individual quest stages, inventory, charm purchases, Geo, Grubs, keys, benches, death and respawn state are outside this merge. Defeating a boss separately may skip a fight on the other save without transferring its rewards. Do not mix campaigns at radically different stages unless you want earlier challenges skipped.

## Backup and recovery

Both players save locally before linking. Active campaigns schedule additional saves after progression changes and about once a minute when safe. Combat, travel, pauses, disconnections and pending saves can delay checkpoints. Use the in-game Quit to Menu option outside combat. It requests a paired checkpoint and waits up to five seconds for confirmation before continuing normal exit. If the partner is disconnected, only the local copy can be saved. Forced closes, boss rooms, death and transitions can skip this step. For explicit confirmation use Save checkpoint together and compare the Matched timestamp. It confirms a shared checkpoint ID, not byte-identical worlds. Keep host checkpoints enabled on the guest.

Each computer retains up to five verified snapshots in Nailmates/campaign-N under its save directory. Launch through Multiplayer to recover from an empty, missing or rejected game file. The loader archives existing files in a recovery subfolder and tries verified snapshots newest first. It cannot detect every readable but logically damaged save. Recovery is local, so a period since the last checkpoint can be lost. There is no remote or cloud backup. Keep an independent copy of the complete save directory including the Nailmates folder.

## Two-client test

Two Wine clients on Linux used disposable save directories. One player opting in alone left the test unlocks separate. After both opted in, both had the combined movement abilities, spell levels, doors, boss milestones and Stag stations sampled by the test. Both recorded checkpoint 20261220182548763. We then emptied the host campaign file and wrote invalid data to the guest campaign file. After restarting, both loaded the merged state, retained their distinct personal values and had four snapshots each. Both original solo save files matched their starting bytes. This sampled selected flags and two failure modes. Native Windows and every quest path remain untested.

## 0.24.1 reconnect and exit

Two isolated Wine clients paired once. The host returned to the title through UIManager.UIReturnToMainMenu. Both saved 20261220183147755. A fresh launch loaded the last seven Geo added on each side (328 and 661). In a new room both reconnected without invoking Pair campaigns. The guest then returned to title and both confirmed 20261220183313963. Both solo files matched their original bytes. These runs used sequential exits outside combat. Simultaneous exits and network failures remain unverified.
