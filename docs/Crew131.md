# 13.1 · 船员成长 / Crew stats

[中文首页](../README_ZH.md) · [English](../README.md)

### 从这里开始

先独立备份战役存档。退出游戏和其他版本，登录 Steam，双击 中文.cmd，从助手启动单人战役。进入战役后，点左侧「船员成长」。默认不开启倍率或无敌。离线时可以查看窗口，不能修改。

- **指定船员**　点击左上角姓名切换对象。同名时对照编号。选中船员离队或换职业后，请重新选择。左侧白字是当前职业基础技能，右侧数字框填入 0–100 后点「应用」。装备和临时效果可能让游戏面板显示不同数值。
- **全员五项 100**　右侧橙色按钮将驾驶、武器、机械、电气、医疗提升到 100，保留已超过 100 的值。对象包括本人和存活的同队人类船员，需要有可用职业。不会把人物等级或所有天赋一起升满。
- **经验和天赋点**　选择「选中船员」或「全队」列。每次可加 1–10000 经验、1–100 额外天赋点，或补到下一级。额外点上限 100，编辑器经验上限 100 万。检查底部回执，批量操作可能仅部分成功。
- **经验倍率**　输入 1.0–20.0，最多一位小数，点「设置倍率」。例如 2.5×，检测到 10 点新增经验会再补 15 点。仅对连接期间检测到的经验净增长补发，不含助手手动加点。切换关卡、结算、读档或其他模组写入时无法保证准确。回到 1× 或全部停止即可关闭。
- **保护**　顶部 ◆ 显示实际无敌人数，姓名下的 ◆ 表示此人无敌。全员保护开关只控制该项。单独开启的角色无敌可能仍有效。全部停止会停止持续效果，不会撤销已经写入的数值。
- **恢复**　↶ 表示有内存备份。仅记录成长页首次改动各项数值前的值，恢复经验时会保留连接期间检测到的正常经验增量；技能和额外点数恢复为首次修改前的备份，可能覆盖之后的增长。若解锁的天赋发生变化，即使数量相同，也会保留当前经验和点数，仍可恢复已备份的技能。离队、重载、断开或关闭后备份可能失效。不会恢复物品、潜艇或游戏存档。
- **解锁职业天赋**　实验功能，仅针对选中船员。读取本机原版职业天赋树，可能激活互斥分支、消耗可用点数或触发永久效果。无法通过数值恢复撤销。请先备份存档；模组职业不建议使用。

### Quick start

Back up your campaign save. Close other builds and Barotrauma, sign in to Steam, run English.cmd and launch a solo campaign from EuropaMate. Select **Crew stats** in the sidebar.

- Pick the crew member by name and ID. Edit a base skill from 0 to 100 and apply it. Equipment and temporary effects can change the displayed total.
- **Max team skills** raises the five base skills to 100 for living human teammates with a job, including you. Higher values are preserved. This does not max character levels.
- Use **Selected** or **Entire team** to add 1–10,000 XP, add extra points up to 100, or reach the next level. The editor caps XP at one million. Check for partial failures in the receipt.
- **Set rate** applies 1.0–20.0× to observed positive XP changes during an active connection. Manual XP grants are excluded. Round transitions, rewards outside a running campaign and other mods may not be tracked accurately. Reset to 1× or use Stop all.
- ◆ shows actual protection. A separate character shield may still be active after team protection ends. Stop all cannot undo completed changes.
- ↶ indicates an in-memory backup of edited fields. Restoring XP preserves observed game gains. Restoring skills or extra points can overwrite later gains. Changes to the unlocked talent set block XP and point restoration, even if the count stays the same. Other skills can still be restored. Backups may be lost when leaving the crew, disconnecting or reloading.
- **Unlock job talents** uses the local vanilla tree for the selected character only. Conflicting branches and permanent effects are possible. A stat restore cannot undo this. Keep a separate save backup.

Offline interface and simulated campaign checks only. No live campaign or achievement guarantees.
