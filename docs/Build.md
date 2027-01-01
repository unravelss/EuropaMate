# 构建与检查 / Build and checks

[中文首页](../README_ZH.md) · [English](../README.md)

### 运行环境 / Requirements

- Windows x64, PowerShell 7 (pwsh), .NET Framework 4.x x64 compiler (csc.exe), Steam and a local copy of vanilla Barotrauma 1.15.41.0. PowerShell must include Roslyn assemblies.
- 使用 PowerShell 7，系统须有 64 位 .NET Framework 编译器。模拟测试另需 .NET 10 Runtime。游戏更新后若版本检查失败，请等待适配。
- Run commands from the repository root. No game files are downloaded. Other game versions are blocked. The optional mock test also needs the .NET 10 runtime.

```powershell
.\build.ps1
.\bin\Check.exe
.\bin\EuropaMate.exe --en
```

### 自定义目录 / Custom installation

The app checks BAROTRAUMA_DIR first, then Steam libraries and conventional SteamLibrary folders on fixed drives. If multiple copies exist, specify the intended folder for both build and launch. Use a trusted local game installation.

自动查找失败时，在同一 PowerShell 会话运行下面的命令。按提示粘贴包含 Barotrauma.exe 的游戏目录。环境变量只对本次会话及其子进程生效。

```powershell
$env:BAROTRAUMA_DIR = Read-Host "Barotrauma folder"
.\build.ps1
.\bin\EuropaMate.exe --zh
```

Use --en or --zh to override the default UI language. Keep both language folders with their matching bridges. Chinese Windows defaults to Chinese, other systems to English. English.cmd and 中文.cmd use the same flags. If you use a custom path, run the executable in the configured shell.

### 离线复核 / Offline checks

```powershell
.\tests\smoke.ps1
.\tests\compat.ps1
.\build.ps1 -Mock -MockLanguage zh
.\build.ps1 -Mock -MockLanguage en
```

Smoke constructs the main form without launching the game, checks titles, row widths and offline locks, and renders dashboard and lesson screenshots under bin. Mock compiles a simulation from tests/Fake90.cs. It uses a local copy of BarotraumaCore.dll under bin/mock. Never distribute the build directory.

模拟测试将本地依赖复制到 bin/mock。不要分享 bin 文件夹。便携版保留启动器和 bin/en、bin/zh 两套主程序、Guide.exe 与同语言 DiveBridge.dll。主程序与个人版请分开运行。


