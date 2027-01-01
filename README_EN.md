![EuropaMate](art/sonar.svg)

[简体中文](README.md)　/　**English**　 · 　[First voyage](docs/First-voyage.md)　 · 　[Build](docs/Build.md)　 · 　[Privacy](SECURITY.md)

# EuropaMate

You are steering a Dugong when the hull springs a leak. Your mechanic has a repair order, yet the water keeps rising. Is the bot welding, looking for fuel, or trying to reach safety?

EuropaMate helps solo captains check what the crew is actually doing, keep a gunner on station and send available bots to emergencies.

**13.0.0-beta.1 pre-release**

[Download the Windows portable ZIP and SHA-256 checksums](https://github.com/unravelss/EuropaMate/releases)

　Windows x64　·　Barotrauma 1.15.41.0　·　Vanilla solo campaign　·　No DLC required

![Crew dashboard shown offline](art/en1.png)

## Portable edition

Extract the whole archive, then double-click **English.cmd**. Keep both language folders intact. Back up your saves and launch the game through EuropaMate.

[Installation and FAQ](docs/Setup_EN.md) · [Test notes](docs/Validation.md)

## Build from source

Use **PowerShell 7** from the repository root. You need a local installation of the supported game. Back up your saves independently before trying it.

```powershell
.\build.ps1
.\bin\EuropaMate.exe --en
```

After building, double-click **English.cmd** to force English. Sign in to Steam, close any running game and choose **Launch game** in EuropaMate. Enter a single-player campaign. [Custom Steam library or failed check?](docs/Build.md)

## A first run in three steps

1. **Home → Coach** explains the controls. Home can display crew and hazard warnings in English. Use **Markers** or `Ctrl + Alt + T` to toggle overlays.
2. Give a gunner a manual turret order in game. Open **Crew → Auto orders**. Eligible bots handle fire, intruders, casualties, leaks and routine repairs. Check their progress in game.
3. **Recall** withdraws eligible orders issued in this session. **Stop all** stops continuous changes and automation. It cannot undo items, upgrades or completed actions.

## Learn the boat

![English wiring lesson](art/enCoach3.png)

Follow the signal from the helm to the engine, then trace the power supply separately. The same coach includes a creature atlas, equipment list, crew diagnostics and a campaign checklist.

Both language builds cover the main dashboard, expert panels, overlay tips, crew receipts and 157 handbook articles plus local weapon and mineral reference pages. The English articles are condensed adaptations. Live names, mod descriptions and game text follow the data supplied by the game. Installation errors may be bilingual.

[How to contribute](CONTRIBUTING.md)

## Scope and validation

This unofficial project includes optional single-player changes such as spawning items, repairing a hull and upgrading systems. It loads a local .NET startup hook when you launch the game. Read [how it works](SECURITY.md) before running it.

Built locally on one Windows machine. Both languages passed offline checks on four dashboard pages and nine coach tabs, alongside simulated campaign tests. Real gameplay, achievements, mods and other PCs remain unverified. This build includes no game files.

[Controls and order rules](docs/First-voyage.md)　 · 　[License](LICENSE)　 · 　[Asset notes](NOTICE.md)
