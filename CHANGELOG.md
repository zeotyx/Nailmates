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
