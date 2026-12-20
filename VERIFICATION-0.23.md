# Nailmates 0.23 test notes

Two isolated Wine clients on one Linux computer used the public relay with private host and public guest builds. The assisted Absolute Radiance statue fight used protected players, scripted HP thresholds, attacks and dialogue. The final 0.23.1 run ended in the workshop after 115.2 and 115.3 seconds. Both clients wrote fresh, visually checked PNGs from the fight. Each image shows a recent combat frame, so remaining boss health is normal.

The test injected Unity mouse events into the menu for all three sliders. Both clients received the exact peer RGB value. End-of-frame checks found changing tints on enabled local and remote slash sprites. Both HUDs showed partner health loss, a pulse and recovery to normal mask size.

A mismatched invite was rejected and the correct one connected. The probe checked motion settings, ping summaries, partner objectives, cost hints and the fight refresh request. A separate downed-host test showed 15 then 14 seconds on the guest. The direction hint used a simulated damage source. Traffic savings and real network performance were not benchmarked.

The Windows installer was exercised under Mono and the Linux installer against a temporary Proton fixture. Native Windows and native Linux gameplay remain untested. The pre-existing SetupHeroRefs loading exception was still logged.
