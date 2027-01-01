# 本地复核 / Local verification
[中文首页](../README_ZH.md) · [English](../README.md)

| 覆盖范围 / Scope | 本次结果 / Result |
| --- | --- |
| Windows x64 + Barotrauma 1.15.41.0 | 同一台主机编译中英文程序和交互模块。Both language builds compiled locally. |
| 安装与完整性 / Installation | 15 项检查。含 Unicode 和空格路径、指定目录、缺失清单、异常程序集、错误版本、模块版本和文本扫描。Path fixtures exercise discovery and metadata only. |
| 界面 / UI | 每种语言遍历 841 次控件遍历（含模拟数据复检），检查按钮文字宽度、四页主面板、未连接时分工锁定、九个陪玩页面、搜索与任务提示。Checked home and growth panel geometry, long names, stale selection and small-window scrolling. Other DPI settings remain unverified. |
| 资料 / Content | 每种语言 157 篇手册，另有本地武器和矿物资料页。测试机加载 72 条生物、170 个默认艇设备条目、12 个接线示例、567 条物品和 10 个战役里程碑。 |
| 模拟战役 / Simulation | 45 PASS groups per language including boarding detection, order ownership, low oxygen, queue handling and multiplayer lock. |
| 英文 / English | 生成后的程序源码扫描不含汉字，安装检查保留双语。英文手册按主题压缩。游戏和模组返回的名称、操作系统消息及玩家输入保持原文。 |

**边界**　本轮未启动真实游戏，未在另一台电脑验证。真实船员行动、游戏画面内排版、热键冲突、成就和大型模组仍需实测。仅做本地文件与代码检查，未做独立安全审计、代码签名或法律授权认定。分享前请查阅 [来源说明](../NOTICE.md)。

**Limits**　Simulated behavior does not establish live compatibility. No second PC, live game, achievement, mod or independent security certification. The build is unsigned. See [source notes](../NOTICE.md).
