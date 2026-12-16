<div align="center">

# 杏子湾 · Apricot Bay

**照料一块菜地、两只小鸡和两只小羊。忙完一天，和金毛元宝一起回家。**

Tend a little garden, care for two chicks and two lambs, then walk home with Yuanbao, your golden retriever.

[**下载 Windows 版 · Play on Windows**](https://github.com/zhanghuize93-maker/ApricotBay/releases/download/v0.2.0/ApricotBay-Windows.zip)　·　[**Unity 2022 工程 · Unity project**](https://github.com/zhanghuize93-maker/ApricotBay/releases/download/v0.2.0/Unity2022.zip)　·　[**版本说明 · Release notes**](https://github.com/zhanghuize93-maker/ApricotBay/releases/tag/v0.2.0)

![小农夫与金毛元宝 · The farmer and Yuanbao outside the red-roofed cottage](docs/screenshots/yuanbao.png)

**3D 田园经营 Demo**　·　Windows x64　·　C# / URP　·　中文界面 / Chinese UI

</div>

## 在杏子湾过一天 · Your first day

出门先给番茄浇水，再去右边的牧场喂小鸡和小羊。晚上回红顶小屋睡一觉，第二天早上七点，第一批鸡蛋和羊毛就会出现在背包里。

Start with a tomato plant. Water it, feed the animals in the pasture to your right, then sleep in the red-roofed cottage. At 7 a.m. your first tomato is ready to pick, and the eggs and wool are already in your bag.

| 菜园 · Garden | 牧场 · Pasture |
| :---: | :---: |
| ![菜园与农舍 · Garden](docs/screenshots/farm.png) | ![五只动物 · Animals](docs/screenshots/pasture.png) |
| 12 块田，种小番茄或金南瓜。<br>Grow tomatoes or pumpkins across 12 plots. | 米粒、糯糯吃小米，云朵、奶糖吃青草。<br>Feed millet to the chicks and grass to the lambs. |
| **桃桃 · Taotao** | **阿禾 · Ahe** |
| ![戴花的桃桃 · Taotao](docs/screenshots/taotao.png) | ![戴黄帽子的阿禾 · Ahe](docs/screenshots/ahe.png) |
| 在小屋前的小路边找桃桃。<br>Meet Taotao on the lane by the cottage. | 阿禾在菜地后的栅栏旁等你。<br>Find Ahe by the fence behind the garden. |
| **回家 · Coming home** | **晚安 · Lights out** |
| ![卧室内景 · Bedroom](docs/screenshots/cottage.png) | ![睡觉 · Asleep under the quilt](docs/screenshots/sleep.png) |
| 走到左侧床边休息。<br>Walk to the bed on the left to rest. | 睡醒后，走到绿色门垫出门。<br>Use the green doormat to leave in the morning. |

## 开始游戏 · Quick start

下载 [Windows 游戏包](https://github.com/zhanghuize93-maker/ApricotBay/releases/download/v0.2.0/ApricotBay-Windows.zip)，完整解压后双击 **ApricotBay.exe**。请保留同目录的文件夹和 DLL。

Extract the entire Windows archive and run **ApricotBay.exe**. No editor is required. The prompts and dialogue are in Chinese. The table below covers the full farming loop.

| 按键 · Key | 操作 | Action |
| --- | --- | --- |
| `WASD` / `Left Shift` | 移动 / 跑步 | Move / run |
| 鼠标右键拖动 / 滚轮 | 户外环视 / 缩放 | Hold right mouse to orbit, scroll to zoom |
| `1` / `2` | 小番茄 / 金南瓜 | Select tomato / pumpkin seeds |
| `E` | 在黄框田格开垦、播种、浇水、收获 | Till, sow, water or harvest on a highlighted plot |
| `E` | 喂食或与村民聊天 | Feed a chick or lamb, or talk to a villager |
| `G` | 摸摸元宝，每天首次增加 1 点亲密度 | Pet Yuanbao for one affection point per day |
| `E` | 门外进屋，床边睡觉，绿色门垫处出门 | Enter at the door, sleep at the bed, leave at the mat |
| `F` | 门外卖出全部收成，每种种子免费补到至少 6 包 | Sell all produce at the door and restock each seed type to at least six |
| `N` | 在户外快速过夜 | Skip to the next morning outdoors |
| `F5` / `Esc` | 保存 / 暂停与帮助 | Save / pause and view controls |

### 收成与售价 · Harvest guide

| 收成 · Produce | 获取条件 · Requirement | 金币 · Coins |
| --- | --- | ---: |
| 小番茄 · Tomato | 浇水 1 天 · 1 watered day | 8 |
| 金南瓜 · Pumpkin | 浇水 2 天 · 2 watered days | 20 |
| 鸡蛋 · Egg | 每只喂过的小鸡次日产 1 枚 · 1 per fed chick the next morning | 5 |
| 羊毛 · Wool | 每只喂过的小羊次日产 1 份 · 1 per fed lamb the next morning | 12 |

忘记浇水只会暂停生长。饲料免费，每只动物每天只结算一次。四只都喂过，第二天就能卖出 **34 金币**。

A dry day pauses crop growth. Feed is free, and each animal produces once per day. Feeding all four earns **34 coins** the next morning.

### 存档 · Saves

互动、过夜、暂停和正常退出时自动保存。单槽 JSON 存档，上一份保留为 `bay1.json.bak`。

The game saves after interactions, overnight, on pause and on a normal exit. It keeps one local save and the previous version as a backup.

```text
%USERPROFILE%\AppData\LocalLow\Bay Studio\Apricot Bay\bay1.json
```

## 开发与构建 · Development

| 工程 · Project | 编辑器 · Editor | 渲染管线 · Pipeline | 验证情况 · Status |
| --- | --- | --- | --- |
| 仓库根目录 · Repository root | 团结引擎 Tuanjie 1.8.3 (2022.3.62t5) | URP 14.1.0 | 已通过 Windows 实机测试 · Windows build tested |
| [Unity2022.zip](https://github.com/zhanghuize93-maker/ApricotBay/releases/download/v0.2.0/Unity2022.zip) | Unity 2022.3 LTS | URP 14.0.11 | 兼容工程，未在原版 Unity 验证 · Untested in the Unity editor |

```bash
git clone https://github.com/zhanghuize93-maker/ApricotBay.git
cd ApricotBay
```

用团结引擎打开仓库根目录，或将独立 Unity 工程解压后添加到 Unity Hub。打开 [Farm.unity](Assets/_Project/Scenes/Farm.unity)，点击 **Play**。角色、动物、菜地和小屋都在运行时生成。用菜单 **Bay → Build Windows** 导出到 `Build/`。

Open the repository root in Tuanjie, or extract the separate Unity project and add it to Unity Hub. Open [Farm.unity](Assets/_Project/Scenes/Farm.unity) and press **Play**. The characters, animals, plots and cottage appear at runtime. Choose **Bay → Build Windows** to export to `Build/`.

| 代码导航 · Code map | 功能 · Responsibility |
| --- | --- |
| [Bay.cs](Assets/_Project/Scripts/Bay.cs) · [BayPlay.cs](Assets/_Project/Scripts/BayPlay.cs) | 初始化、存档、输入与界面 · Startup, persistence, input and HUD |
| [Harvest.cs](Assets/_Project/Scripts/Harvest.cs) | 种植、喂养、跨日和交易 · Crops, feeding, daily updates and sales |
| [Village.cs](Assets/_Project/Scripts/Village.cs) | 动物跟随、对话、室内外切换 · Companions, dialogue and room transitions |
| [People.cs](Assets/_Project/Scripts/People.cs) · [Animals.cs](Assets/_Project/Scripts/Animals.cs) | 角色与动物的程序化建模 · Procedural character and animal models |
| [Orchard.cs](Assets/_Project/Scripts/Orchard.cs) · [Cottage.cs](Assets/_Project/Scripts/Cottage.cs) | 农场与卧室布景 · Farm and bedroom scenery |
| [BaySetup.cs](Assets/Editor/BaySetup.cs) · [BayPreview.cs](Assets/_Project/Scripts/BayPreview.cs) | 编辑器构建与实机测试 · Editor builds and player tests |

### 实机测试 · Reproduce the playtest

在解压目录打开 PowerShell，执行以下命令。测试会跳过玩家存档，更新程序旁的七张 PNG 截图并自动退出。

In the extracted game folder, run the following in PowerShell. The test bypasses the player save, refreshes seven PNGs beside the executable and exits automatically.

```powershell
Start-Process .\ApricotBay.exe -ArgumentList '-bayPreview -screen-fullscreen 0 -screen-width 1160 -screen-height 690 -logFile playtest.log' -Wait
Select-String -Path .\playtest.log -Pattern 'BAY PLAYTEST PASSED|FAILED'
```

测试覆盖重复喂食、金毛亲密度、两位村民对话、进屋睡觉、存档序列化和售卖。卖出 2 枚鸡蛋、2 份羊毛、1 个番茄和 1 个南瓜后，余额应为 **62 金币**。

The test checks daily feeding limits, affection, both conversations, sleep, save serialization and trading. Two eggs, two bundles of wool, a tomato and a pumpkin should bring the balance to **62 coins**.
