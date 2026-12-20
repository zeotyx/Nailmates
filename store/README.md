# Microsoft Store submission

This x64 Windows desktop package contains the Nailmates manager and public 0.24.1 mod. The mod uses the existing Steam game. The package does not include Hollow Knight. The preview identity is for packaging tests only.

## Associate the reservation

Reserve the product name in Partner Center. In Product identity, copy these exact values to GitHub repository variables under Settings → Secrets and variables → Actions → Variables. Use the public identity fields only. Do not copy ID documents, private keys or account credentials.

| Repository variable | Partner Center field |
|---|---|
| STORE_IDENTITY_NAME | Package/Identity/Name |
| STORE_PUBLISHER | Package/Identity/Publisher including CN= |
| STORE_PUBLISHER_DISPLAY_NAME | Package/Properties/PublisherDisplayName |
| STORE_DISPLAY_NAME | Reserved display name |

Run **Actions → Microsoft Store MSIX → Run workflow** on main. Download the Nailmates-MSIX artifact and extract it. Match the SHA-256 sidecar. Only use the Store-named MSIX with the assigned identity for Partner Center. The artifact is unsigned pending certification. Do not distribute the preview as a trusted installer. The package version starts at 1.0.0.0 independently of the bundled mod. Increment the third component in Build.ps1 for later submissions. Keep the last component zero. Update the pinned mod archive, digest and window test together with the installer version.

## Listing draft

**Short description**

Manage Nailmates co-op for Hollow Knight on Steam. Check game files, install the mod and restore the previous setup.

**Description**

Play a linked campaign with a friend. Nailmates adds room-code multiplayer, shared progression for supported unlocks and separate player inventories. Both players need matching versions. This unofficial community utility requires a separately purchased Windows Steam copy of Hollow Knight, version 1.5.78.11833. It is independent of Team Cherry.

Close the game, check your installation and review the game folder before installing. The manager backs up local save files and downloads missing mod dependencies from GitHub. Start Hollow Knight, choose Multiplayer and create a campaign copy. Meet in the same room and pair your campaigns once. Keep independent save backups. Quest choices and some room changes remain local.

Use Uninstall inside Nailmates to restore managed game files before removing the Windows app. Removing the app alone leaves changes in the Steam folder. Internet access is required for multiplayer and dependency downloads.

**Reviewer notes and runFullTrust justification**

Nailmates is a .NET Framework Windows Forms desktop manager running as the current user. It needs desktop access to locate the Steam library, inspect and back up files, modify the selected game's Managed folder with consent, and launch the installed game. The mod is bundled. Missing Modding API 77, HKMP 2.4.3 and HkmpPouch 2.0.0r packages are fetched from GitHub and checked against pinned digests. The Store edition has no GitHub mod version selector. Test relay checks connectivity without a game. Installation requires a licensed game and a writable folder. Use a disposable save profile. Choose Check files, Install Nailmates and confirm the folder, launch the game, verify Multiplayer, then close it and use Uninstall.

## Before submission

- Confirm the listing name, publisher, categorization, content rights and distribution permissions, including those for dependencies and game modifications.
- Supply a public privacy policy covering the manager, external downloads, relay operator, IP addresses, room credentials, gameplay data, retention, support contact and user rights. Confirm actual relay logging and retention with the operator before publication.
- Complete Partner Center age ratings and privacy declarations, including online player interaction. Supply screenshots of the Store build, a support URL and reviewer access instructions.
- Test the final package on Windows 10/11 with a licensed game. Verify writes survive restart, backup location, mod removal, manager removal, upgrades and relay access. Run Windows App Certification Kit and resolve any failures. Certification and signing are separate from CI.
