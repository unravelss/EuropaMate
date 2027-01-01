# Installation and FAQ
[简体中文](Setup.md) · [Home](../README_EN.md)

### Portable build

1. Use 64-bit Windows with .NET Framework 4.x and a local Steam installation of Barotrauma 1.15.41.0. No DLC is required for the vanilla solo campaign. Back up saves independently.
2. Extract the entire archive to a trusted local folder. Exit any running game and other assistant versions. Keep both language folders intact. Never mix bridge binaries.
3. Sign in to Steam. Double-click **English.cmd** for English or **中文.cmd** for Simplified Chinese. **bin/EuropaMate.exe** follows the Windows language.
4. Select **Launch game**. Enter a single-player campaign and wait for inventory. Keep a gunner on manual orders. Turn on **Crew → Auto orders**, then choose **Coach**.
5. Open **bin/Guide.exe** for the standalone handbook, or press Ctrl+Alt+G while EuropaMate is running.

### Wrong installation or more than one library?

Browse local files through Steam. Open PowerShell in the extracted folder and enter the directory containing Barotrauma.exe without quotes when prompted.

```powershell
$env:BAROTRAUMA_DIR = Read-Host "Game folder"
.\bin\EuropaMate.exe --en
```

### Why does startup stop?

The version check rejects unknown builds. Verify game files and extraction before retrying. Do not substitute binaries from other versions. The portable edition needs no compiler. Source users should follow [Build](Build.md). The preview is unsigned. Do not run it if provenance or checksums are unclear.

### Missing markers or hotkeys?

Check game focus, campaign link and enabled shortcuts. Toggle markers with Ctrl+Alt+T. The old Ctrl+Alt+H card takes priority over new item tips. Try borderless mode and check actual bindings. If already paused before search, resume in game.

### Why did automation stop?

Manual dispatch, actor changes and stale data pause auto orders. Re-enable after reconnecting. Ctrl+Alt+X recalls eligible assistant orders. Ctrl+Shift+F11 stops ongoing changes. Completed upgrades and spawned items persist.

### Achievements and mods?

Unverified. Keep a separate vanilla save. A manifest check cannot validate mod scripts. Both editions use the same game saves. See [Privacy](../SECURITY.md).
