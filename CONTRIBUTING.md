# Working on Nailmates

Read the [source-available license](LICENSE) before contributing. For bug reports include both game versions, host or guest role, area, steps and expected behavior. Remove codes, passwords, private paths and chat from screenshots and logs.

## Build locally

Use Bash and a .NET SDK with Roslyn. Install the game and dependencies in the [player guide](README.md) first. Pass the absolute path to the Windows game's Managed folder.

```bash
bash scripts/build.sh "/path/to/Hollow Knight/hollow_knight_Data/Managed"
```

The output is `build/SharedBoss/SharedBoss.dll`. Use isolated saves for multiplayer changes. Include both players' observations in a pull request. Never commit game assemblies, private credentials, saves or third-party skins. The hosted relay is maintained separately.

By submitting a contribution, you grant the project permission to use, modify and distribute it with Nailmates under the project license. Only submit material you can license.
