<p align="center"><a href="README.md">English</a>　/　<strong>简体中文</strong>　 · 　<a href="docs/Setup.md">安装帮助</a>　 · 　<a href="https://github.com/unravelss/EuropaMate/issues">反馈问题</a></p>

![EuropaMate · Barotrauma](art/sonar.svg)

<p align="center"><strong>《潜渊症》单人战役助手，帮你调度船员、排查电路、读懂险情。</strong></p>

<p align="center">
  <a href="https://github.com/unravelss/EuropaMate/releases/download/v13.1.0/EuropaMate-13.1.0-win-x64.zip"><img src="art/download-zh.svg" width="286" alt="下载 Windows 便携版"></a>
</p>

<p align="center">
  <a href="https://github.com/unravelss/EuropaMate/releases/download/v13.1.0/EuropaMate-13.1.0-win-x64.zip">便携版 ZIP</a> · <a href="https://github.com/unravelss/EuropaMate/releases">Releases</a> · <a href="https://github.com/unravelss/EuropaMate/releases/download/v13.1.0/SHA256SUMS.txt">SHA-256</a><br>
  <strong>13.1.0</strong>　·　Windows x64　·　Barotrauma 1.15.41.0　·　无需 DLC
</p>

## 13.1 新增船员成长

按姓名和编号选人，编辑五项技能，或为全队补到 100。经验倍率可设为 1 至 20 倍，支持查看无敌状态和恢复本次连接中的数值备份。[使用说明与恢复限制](docs/Crew131.md)

![船员成长面板，模拟数据](art/zh-growth.png)

## 第一次出航

1. **备份战役存档**，登录 Steam，退出已打开的游戏。确认电脑已安装 .NET Framework 4.x。
2. **完整解压**上方的便携包，双击 `中文.cmd`。英文界面用 `English.cmd`。保留两个语言目录，无需编译。
3. 在助手中点 **启动单机游戏**，进入单人战役。想先看攻略？直接打开 `bin/Guide.exe`。

> [!IMPORTANT]
> 这是未签名的社区版本。助手通过本地 .NET 启动钩子加载模块。生成物品或升级可能永久改变存档。请先阅读[工作原理与隐私说明](SECURITY.md)。

## 一个人开儒艮，先管哪件事？

| 遇到的情况 | 你可以这样做 |
| --- | --- |
| 船在进水，炮手却离开了岗位 | 先在游戏里手动安排炮手，再开启 **船员管理 → 自动分工**。查看维修员实际在做什么，确认是否已经开始堵漏。 |
| 不知道眼前的设备有什么用 | 打开 **新手**，指向设备按 `Ctrl + Alt + J`。按 `Ctrl + Alt + T` 切换标记。 |
| 引擎不转 | 打开 **游戏百科 → 电路追踪**，先查驾驶台的控制信号，再查引擎供电。接线存在并不意味着有电。 |

![中文主面板，离线示例](art/zh0.png)

### 从驾驶台到引擎

![中文接线教学，离线示例](art/zhCoach3.png)

中英文各有 157 篇攻略，涵盖生物、设备、战役和船员。武器、弹药与矿物资料从本机游戏读取。英文攻略为精简改写，模组和游戏内名称可能保留原语言。

**想接回指挥权？** 按 `Ctrl + Alt + X` 撤回本次可撤的助手指令。按 `Ctrl + Shift + F11` 停止持续效果和自动化。已经完成的操作不会回滚。

[首次出航与快捷键](docs/First-voyage.md) · [安装与排错](docs/Setup.md) · [参与翻译](CONTRIBUTING.md)

## 测试范围与源码

已在一台 Windows 电脑完成双语界面离线检查与模拟战役测试。本次发布未验证真实战役、AI 寻路、成就、模组和其他电脑的兼容性。[检查记录](docs/Validation.md)

<details>
<summary>从源码构建 · PowerShell 7</summary>

安装支持版本的游戏后，在仓库根目录运行以下命令。构建时会引用本机游戏程序集。

```powershell
.\build.ps1
.\bin\EuropaMate.exe --zh
```

[构建说明](docs/Build.md)

</details>

非官方社区项目，不附游戏文件。 [许可协议](LICENSE) · [资源与署名](NOTICE.md)
