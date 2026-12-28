# Grim Dawn · DPYes + GDIB

[中文](#中文) · [English](#english) · [下载生成器 / Download v1.1.0](https://github.com/JImmyHui2017/GrimDawn-DPYes-GDIB/releases/download/v1.1.0/GrimDawn-DPYes-GDIB-v1.1.0-x64.zip)

## 中文

让《恐怖黎明》64 位版同时加载 DPYes 和 GDIB 装备盒子。两个 MOD 都使用 `x64\winmm.dll`，直接安装会互相覆盖。这个补丁让两个原版加载器各用一个文件名，启动一次游戏就能用 **F5** 打开 DPYes、用 **F8** 打开 GDIB。

### 离线生成器

1. [下载 v1.1.0](https://github.com/JImmyHui2017/GrimDawn-DPYes-GDIB/releases/download/v1.1.0/GrimDawn-DPYes-GDIB-v1.1.0-x64.zip)，解压后运行 **GrimDawn-Generator.exe**。两个 MOD 的主体文件仍需按下方说明安装。
2. 点击「浏览」或粘贴路径。第一栏选 DPYes 18p 汉化包的 `x64\winmm.dll`，第二栏选 GDIB 1.3.1.2-bugfix.4 包的 `winmm.dll`。两个包可以解压到不同盘符。请选加载器，主体文件 `DPYes.dll` 和 `GDIB.dll` 各自由原版加载器查找。
3. 选择输出位置，点击「生成补丁」。打开新建的 `GrimDawn-DPYes-GDIB\x64`。若同名文件夹已存在，请选择其他位置。
4. 退出游戏，备份游戏目录中已有的 `x64\winmm.dll`，把生成的 **三个 DLL 一起** 复制到 `Grim Dawn\x64`。

生成器离线读取文件，按大小和 SHA-256 核对两个实测加载器。仅接受下列两个文件指纹。遇到版本不匹配时请核对安装包和选择顺序。路径只用于找到原文件，生成器将它们改名复制到输出目录，并写出内置的兼容 DLL。生成后可移走原始安装包。

### 手动安装

1. 退出游戏。备份 `Grim Dawn\x64\winmm.dll`，并准备好两个 MOD 的原始安装包。发布包提供生成器和转发 DLL，两个 MOD 需另行准备。
2. 按各自说明安装主体文件。测试用的 DPYes 18p 汉化版将 `DPYes.dll`、`DPYesCore.dll` 和 `DPYes` 文件夹放在游戏根目录。[GDIB](https://github.com/limalivy/gdia/releases) 的主体放在 `%LOCALAPPDATA%\GDIB\GDIB.dll`。
3. 从两个原始安装包分别复制下表中的文件到游戏的 `x64` 文件夹。先分别改名，再放入同一目录。
4. 下载[兼容补丁](https://github.com/JImmyHui2017/GrimDawn-DPYes-GDIB/releases/download/v1.1.0/GrimDawn-DPYes-GDIB-v1.1.0-x64.zip)，最后把压缩包里的 `x64\winmm.dll` 放进游戏的 `x64` 文件夹。

| 来源 | 游戏目录中的最终路径 |
| --- | --- |
| DPYes 包中的 `x64\winmm.dll` | `x64\DPYes_WinMM.dll` |
| GDIB 包中的 `winmm.dll` | `x64\GDIB_WinMM.dll` |
| 本补丁的 `x64\winmm.dll` | `x64\winmm.dll` |

从 Steam 启动 64 位游戏。GDIB 大约在进程启动 15 秒后初始化。进入角色并关闭共享仓库，再按 **F8**。若启动时报缺少 DLL，请核对上表中的文件名和扩展名。

### 测试与维护

实测环境为 Windows x64、Steam《恐怖黎明》1.3.1.2（构建 26655545）、DPYes 18p 汉化版和 GDIB 1.3.1.2-bugfix.4。两个 MOD 在同一进程中加载，中文 DPS 窗口可见，DPYes 配置面板有打开记录，GDIB 能读取库存并反复开关面板。传送、战斗数值准确性及装备存取仍待验证。

切回单个 MOD 时，退出游戏，用该 MOD 原包的 `winmm.dll` 覆盖游戏的 `x64\winmm.dll`。更新时，安装器可能覆盖或拒绝双加载入口。请先切回对应 MOD，更新后按上表重新放置三个文件。其他版本的兼容性需另行验证。

### 工作原理

冲突发生在启动时。两个 MOD 都需要游戏目录里的同一个文件名，后复制的文件会覆盖先复制的文件。F5 和 F8 到游戏运行后才起作用。

```mermaid
flowchart TD
    Game["Grim Dawn.exe · x64"] --> Patch["winmm.dll"]
    Patch -->|timeGetTime| DP["DPYes_WinMM.dll"]
    Patch -->|"timeBeginPeriod / timeEndPeriod"| Box["GDIB_WinMM.dll"]
    DP --> Core["DPYes.dll → DPYesCore.dll · F5"]
    Box --> Items["GDIB.dll · F8"]
    DP --> System["Windows · System32 / winmm.dll"]
    Box --> System
```

**为什么只要一张表就能加载两个 MOD？** 在这个 Steam 构建中，游戏启动时会向 WinMM 请求三个计时函数。Windows 允许 DLL 的导出表把函数指向另一个模块。系统解析下面三个导入项时，就会载入两套加载器，并执行各自的初始化逻辑。两个加载器继续将计时调用交给 Windows 的系统库。

| 游戏导入的函数 | 转发目标 | 作用 |
| --- | --- | --- |
| `timeGetTime` | DPYes | 读取计时值 |
| `timeBeginPeriod`、`timeEndPeriod` | GDIB | 成对请求和释放计时精度 |

**为什么换路径后生成的兼容 DLL 一样？** [winmm.def](winmm.def) 记录的是同目录下的模块名。玩家选择的绝对路径仅供生成器读取输入。转发器本身只有数据，没有入口函数和可执行代码。它保留实测系统的 180 个命名导出和一个仅按序号访问的导出，便于其他组件调用。

该方案依赖游戏启动时同时解析两组函数。若游戏更新后导入项有变化，需重新核对。两个 MOD 运行期间的渲染、输入和物品逻辑仍由各自实现。

### 编译

在仓库根目录打开 Visual Studio 的 x64 Native Tools 命令提示符，运行文末的两条命令。第二条命令会将第一步构建的转发器嵌入生成器。

## English

Run DPYes and Grim Dawn Item Box (GDIB) together in 64-bit Grim Dawn. Both mods ship a file named `x64\winmm.dll` for the same slot. This patch gives each loader its own filename. Use **F5** for DPYes and **F8** for GDIB in the same session.

### Offline generator

1. [Download v1.1.0](https://github.com/JImmyHui2017/GrimDawn-DPYes-GDIB/releases/download/v1.1.0/GrimDawn-DPYes-GDIB-v1.1.0-x64.zip), extract the ZIP and run **GrimDawn-Generator.exe**. Install the mod cores as described below.
2. Browse or paste the path to `x64\winmm.dll` from DPYes 18p CN in the first field and `winmm.dll` from GDIB 1.3.1.2-bugfix.4 in the second. The archives can be extracted on different drives. Choose the loaders. Each original loader locates its own core, `DPYes.dll` or `GDIB.dll`.
3. Choose an output location and click **Generate**. Open the new `GrimDawn-DPYes-GDIB\x64` folder. Choose another location if the output folder already exists.
4. Exit the game, back up the existing `x64\winmm.dll` and copy **all three DLLs** together into `Grim Dawn\x64`.

The generator reads files locally and checks their sizes and SHA-256 hashes against the two tested loaders below. Only these exact builds are accepted. If validation fails, check the versions and field order. The generator copies both loaders under fixed names and writes the embedded forwarder. You can move the original archives afterward.

### Manual installation

1. Exit the game. Back up `Grim Dawn\x64\winmm.dll` and have both original mod archives ready. The release includes the generator and forwarder. Obtain both mods separately.
2. Install the main files following each mod’s instructions. The tested Chinese build of DPYes 18p places `DPYes.dll`, `DPYesCore.dll` and the `DPYes` folder in the game root. Install [GDIB](https://github.com/limalivy/gdia/releases) at `%LOCALAPPDATA%\GDIB\GDIB.dll`.
3. Copy each original loader from its own archive. Rename each copy as shown below before placing both in the same folder.
4. [Download the patch](https://github.com/JImmyHui2017/GrimDawn-DPYes-GDIB/releases/download/v1.1.0/GrimDawn-DPYes-GDIB-v1.1.0-x64.zip). Copy its `x64\winmm.dll` into the game's `x64` folder last.

| Source | Final path under Grim Dawn |
| --- | --- |
| `x64\winmm.dll` from DPYes | `x64\DPYes_WinMM.dll` |
| `winmm.dll` from GDIB | `x64\GDIB_WinMM.dll` |
| `x64\winmm.dll` from this patch | `x64\winmm.dll` |

Launch the 64-bit game from Steam. GDIB initializes about 15 seconds after launch. Enter the world with a character, close the shared stash and press **F8**. If the game reports a missing DLL at startup, check all three filenames and extensions.

### Testing and updates

Tested on Windows x64 with Grim Dawn 1.3.1.2 (Steam build 26655545), DPYes 18p Chinese edition and GDIB 1.3.1.2-bugfix.4. Both mods loaded in one process. The DPS overlay appeared, DPYes recorded a configuration panel visit, and GDIB read the inventory and opened and closed repeatedly. Teleportation, combat data accuracy and item transfers remain untested.

To switch back to one mod, exit the game and replace `x64\winmm.dll` with that mod’s original loader. An updater may overwrite or reject the forwarder. Restore the original loader before updating, then repeat the three-file setup above. Other versions need separate testing.

### How it works

The two installers target the same filename at startup. Whichever loader is copied last wins. Hotkeys only come into play once the mods are running.

```mermaid
flowchart TD
    Game["Grim Dawn.exe · x64"] --> Patch["winmm.dll"]
    Patch -->|timeGetTime| DP["DPYes_WinMM.dll"]
    Patch -->|"timeBeginPeriod / timeEndPeriod"| Box["GDIB_WinMM.dll"]
    DP --> Core["DPYes.dll → DPYesCore.dll · F5"]
    Box --> Items["GDIB.dll · F8"]
    DP --> System["Windows · System32 / winmm.dll"]
    Box --> System
```

**How can a table load two mods?** This Steam build imports three WinMM timer functions at startup. A Windows DLL export can point to a function in another module. Resolving the three imports brings both original loaders into the process and runs their initializers. Both loaders pass timer calls on to the Windows system library.

| Game import | Target | Purpose |
| --- | --- | --- |
| `timeGetTime` | DPYes | Read the timer |
| `timeBeginPeriod`, `timeEndPeriod` | GDIB | Request and release timer resolution as a pair |

**Why is the forwarder identical for different paths?** [winmm.def](winmm.def) refers to module names in the same directory. Absolute paths are used only to read the two inputs. The forwarder is data only, with no entry point or executable code. It preserves the tested system’s 180 named exports and one ordinal-only export for other callers.

This depends on the game resolving both groups of imports at startup. Recheck those imports after game updates. Each mod still implements its own rendering, input handling and item logic.

### Build

Run both commands from the repository root in a Visual Studio x64 Native Tools Command Prompt. The second command embeds the forwarder built in the first step into the generator.

```bat
link /dll /machine:x64 /noentry /nodefaultlib /def:winmm.def /out:winmm.dll
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x64 /optimize+ /resource:winmm.dll,GrimDawn.forwarder /out:GrimDawn-Generator.exe Generator.cs
```

### 文件校验 / SHA-256

| 输入加载器 / Input loader | SHA-256 |
| --- | --- |
| DPYes 18p CN | `78aa88c90f6c0e7499d0879d166c817df68a75fae9d0fa3fb9c8421ac44050bc` |
| GDIB 1.3.1.2-bugfix.4 | `99f1b97ab7d6cd71868926fa0b47a6395e66b055b92c0463eacfc929d67db845` |

**v1.1.0 · winmm.dll · SHA-256**

```text
764205027a6f31011ea32d0a4e13945318487161ab608e960d98b15adc8583d4
```
