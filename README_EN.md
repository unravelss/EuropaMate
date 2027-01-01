<p align="center"><strong>English</strong>　/　<a href="README_ZH.md">简体中文</a>　 · 　<a href="docs/Setup_EN.md">Installation</a>　 · 　<a href="https://github.com/unravelss/EuropaMate/issues">Report a bug</a></p>

![EuropaMate · Barotrauma](art/sonar.svg)

<p align="center"><strong>A Barotrauma companion for solo captains. Dispatch crew, trace wiring and understand alarms.</strong></p>

<p align="center">
  <a href="https://github.com/unravelss/EuropaMate/releases/download/v13.1.0/EuropaMate-13.1.0-win-x64.zip"><img src="art/download-en.svg" width="286" alt="Download for Windows"></a>
</p>

<p align="center">
  <a href="https://github.com/unravelss/EuropaMate/releases/download/v13.1.0/EuropaMate-13.1.0-win-x64.zip">Portable ZIP</a> · <a href="https://github.com/unravelss/EuropaMate/releases">Releases</a> · <a href="https://github.com/unravelss/EuropaMate/releases/download/v13.1.0/SHA256SUMS.txt">SHA-256</a><br>
  <strong>13.1.0</strong>　·　Windows x64　·　Barotrauma 1.15.41.0　·　No DLC required
</p>

## New in 13.1 · Crew stats

Pick a crew member by name and ID to edit five skills, or bring the team up to 100. Set XP gains from 1× to 20×. Check the shield indicator and restore backed-up stats during the session. [Limits and recovery](docs/Crew131.md)

![Crew stats with simulated data](art/en-growth.png)

## First launch

1. **Back up your campaign save.** Sign in to Steam and close Barotrauma. You’ll need .NET Framework 4.x.
2. **Extract the entire portable ZIP** and run `English.cmd`. For Simplified Chinese, run `中文.cmd`. Keep both language folders. No build tools are required.
3. Select **Launch game** in EuropaMate and enter a solo campaign. To read the handbook without launching the game, open `bin/Guide.exe`.

> [!IMPORTANT]
> This unsigned community build loads a local .NET startup hook. Optional changes such as item spawning and upgrades can persist in your save. Read [how it works](SECURITY.md) before playing.

## Your first dive in a Dugong

| What’s happening? | What to try |
| --- | --- |
| The hull is leaking and you need the gunner on station | Give the gunner a manual turret order in game. Enable **Crew → Auto orders** and check whether the mechanic has actually started welding. |
| You don’t recognize a device | Open **Coach**, point at the device and press `Ctrl + Alt + J`. Toggle markers with `Ctrl + Alt + T`. |
| The engine won’t turn | Open the wiring guide. Trace the control signal from the helm, then check the power supply separately. A connected wire doesn’t guarantee power. |

![English crew dashboard shown offline](art/en1.png)

### From the helm to the engine

![English wiring lesson shown offline](art/enCoach3.png)

Each language includes 157 handbook articles covering creatures, equipment, crew and campaign tasks. Weapon, ammunition and mineral data come from your local installation. English articles are condensed adaptations. Live names and mod descriptions follow the source language.

**Taking back control?** Press `Ctrl + Alt + X` to recall eligible orders issued by the assistant this session. Press `Ctrl + Shift + F11` to stop automation and continuous effects. Completed changes remain in place.

[Controls and crew orders](docs/First-voyage.md) · [Troubleshooting](docs/Setup_EN.md) · [Contribute](CONTRIBUTING.md)

## Testing and source

Both languages passed offline interface checks and simulated campaign tests on one Windows PC. Live gameplay, bot pathfinding, achievements, mods and other computers remain unverified for this release. [Test notes](docs/Validation.md)

<details>
<summary>Build from source · PowerShell 7</summary>

Install the supported game version first. Run these commands from the repository root to build against your local game assemblies.

```powershell
.\build.ps1
.\bin\EuropaMate.exe --en
```

[Build instructions](docs/Build.md)

</details>

Unofficial community project. No game files are bundled. [License](LICENSE) · [Credits and asset notes](NOTICE.md)
