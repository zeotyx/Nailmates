# Nailmates 0.25 two-player regression

From the repository root, build the public mod with scripts/build.sh and the Steam Managed directory. Run the following on Linux with Wine, Steam Hollow Knight 1.5.78.11833 with Modding API, HKMP and HkmpPouch installed, a graphical session, and access to the public relay.

```sh
bash tests/qa25/run.sh /path/to/disposable-normal-save.dat
```

The save must have the Hall of Gods and Absolute Radiance unlocked. The script runs two game windows and connects to an unlisted room. Both Wine prefixes are temporary, with copies of the input in slot 2. Never install Probe.dll in the normal game. The probe changes copied progression, forces a disconnect, simulates a rescue, moves characters and accelerates the boss through its phases. The real-time fight checks require manual inspection of the saved images for graphical problems. An automated pose check only tests the chosen clips.

The last temporary directory is recorded in build/250/path. It contains the invitation and save copies. Keep it private. Screenshots, logs, and per-frame positions stay there. The frame report in build/250/frames.csv matches each guest sample to the closest host time. It covers tracked hazards in the sampled portion of Absolute Radiance. Shared projectile IDs alone do not establish positional or collision agreement.

The runner requires an empty slot 1. Use a fresh run for each build. To check damaged-save recovery separately, close the clients, preserve both temporary slot 1 primaries, and substitute empty or invalid data only in the temporary prefixes after confirming that verified backups exist. The game must preserve that data under recovery-* before restoring a valid checkpoint.

For the archived-save check use an empty host primary and a guest primary containing exactly `invalid test data` without a newline. After restoring, run `python3 tests/qa25/recovery.py /tmp/nm22-XXXXXXXX` with that test directory. This check is read-only.
