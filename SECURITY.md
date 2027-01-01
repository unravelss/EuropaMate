# 隐私与运行方式 / Privacy and runtime

- 助手从本机游戏目录读取原版数据，检查游戏版本。通过助手启动游戏时，子进程使用 DOTNET_STARTUP_HOOKS 加载 DiveBridge.dll。两端用本次会话的本地共享内存传递状态和操作。仅用于原版单人战役。
- The bridge runs inside the game process. It reads game state and can change orders, items and campaign progress. Only run source and builds you trust. The assistant does not use an online translation service. Steam and the game have their own network behavior.
- 读取本机 Steam 游戏库、模组元数据和原版存档。助手启动时和启动游戏前可在本机自动备份。个人版与开源版访问同一套游戏存档，请不要同时运行。
- Settings, reading history and backups live under %LOCALAPPDATA%\EuropaMate-13.1. Restoring a backup can replace a game save. Keep an independent copy. Achievement compatibility is unknown.
- 提交问题时只写系统、游戏版本、复现步骤和经过脱敏的截图。不要附存档、个人记录、完整路径、账户信息、游戏 DLL 或原始日志。
- Report only redacted reproduction steps. Do not publish credentials or private files. No public reporting channel has been configured for this preview.
