# Grim Dawn · DPYes + GDIB

[中文](#中文) · [English](#english) · [下载补丁 / Download v1.0.0](https://github.com/JImmyHui2017/GrimDawn-DPYes-GDIB/releases/download/v1.0.0/GrimDawn-DPYes-GDIB-v1.0.0-x64.zip)

## 中文

让《恐怖黎明》64 位版同时加载 DPYes 和 GDIB 装备盒子。两个 MOD 都使用 `x64\winmm.dll`，直接安装会互相覆盖。这个补丁让两个原版加载器各用一个文件名，启动一次游戏就能用 **F5** 打开 DPYes、用 **F8** 打开 GDIB。

### 安装

1. 退出游戏。备份 `Grim Dawn\x64\winmm.dll`，并准备好两个 MOD 的原始安装包。补丁只提供转发 DLL，两个 MOD 需另行准备。
2. 按各自说明安装主体文件。测试用的 DPYes 18p 汉化版将 `DPYes.dll`、`DPYesCore.dll` 和 `DPYes` 文件夹放在游戏根目录。[GDIB](https://github.com/limalivy/gdia/releases) 的主体放在 `%LOCALAPPDATA%\GDIB\GDIB.dll`。
3. 从两个原始安装包分别复制下表中的文件到游戏的 `x64` 文件夹。先分别改名，再放入同一目录。
4. 下载[兼容补丁](https://github.com/JImmyHui2017/GrimDawn-DPYes-GDIB/releases/download/v1.0.0/GrimDawn-DPYes-GDIB-v1.0.0-x64.zip)，最后把压缩包里的 `x64\winmm.dll` 放进游戏的 `x64` 文件夹。

| 来源 | 游戏目录中的最终路径 |
| --- | --- |
| DPYes 包中的 `x64\winmm.dll` | `x64\DPYes_WinMM.dll` |
| GDIB 包中的 `winmm.dll` | `x64\GDIB_WinMM.dll` |
| 本补丁的 `x64\winmm.dll` | `x64\winmm.dll` |

从 Steam 启动 64 位游戏。GDIB 大约在进程启动 15 秒后初始化。进入角色并关闭共享仓库，再按 **F8**。若启动时报缺少 DLL，请核对上表中的文件名和扩展名。

### 测试与维护

实测环境为 Windows x64、Steam《恐怖黎明》1.3.1.2（构建 26655545）、DPYes 18p 汉化版和 GDIB 1.3.1.2-bugfix.4。两个 MOD 在同一进程中加载，中文 DPS 窗口可见，DPYes 配置面板有打开记录，GDIB 能读取库存并反复开关面板。传送、战斗数值准确性及装备存取仍待验证。

切回单个 MOD 时，退出游戏，用该 MOD 原包的 `winmm.dll` 覆盖游戏的 `x64\winmm.dll`。更新时，安装器可能覆盖或拒绝双加载入口。请先切回对应 MOD，更新后按上表重新放置三个文件。其他版本的兼容性需另行验证。

### 实现与编译

游戏启动时会导入三个计时函数。`timeGetTime` 转发到 DPYes，`timeBeginPeriod` 和 `timeEndPeriod` 转发到 GDIB。Windows 解析这些导入时会加载两个原版 DLL。转发器没有可执行代码。用 Visual Studio 的 x64 Native Tools 命令提示符在仓库根目录运行文末的命令即可编译。

## English

Run DPYes and Grim Dawn Item Box (GDIB) together in 64-bit Grim Dawn. Both mods ship a file named `x64\winmm.dll` for the same slot. This patch gives each loader its own filename. Use **F5** for DPYes and **F8** for GDIB in the same session.

### Installation

1. Exit the game. Back up `Grim Dawn\x64\winmm.dll` and have both original mod archives ready. The patch supplies only the forwarder. Obtain both mods separately.
2. Install the main files following each mod’s instructions. The tested Chinese build of DPYes 18p places `DPYes.dll`, `DPYesCore.dll` and the `DPYes` folder in the game root. Install [GDIB](https://github.com/limalivy/gdia/releases) at `%LOCALAPPDATA%\GDIB\GDIB.dll`.
3. Copy each original loader from its own archive. Rename each copy as shown below before placing both in the same folder.
4. [Download the patch](https://github.com/JImmyHui2017/GrimDawn-DPYes-GDIB/releases/download/v1.0.0/GrimDawn-DPYes-GDIB-v1.0.0-x64.zip). Copy its `x64\winmm.dll` into the game's `x64` folder last.

| Source | Final path under Grim Dawn |
| --- | --- |
| `x64\winmm.dll` from DPYes | `x64\DPYes_WinMM.dll` |
| `winmm.dll` from GDIB | `x64\GDIB_WinMM.dll` |
| `x64\winmm.dll` from this patch | `x64\winmm.dll` |

Launch the 64-bit game from Steam. GDIB initializes about 15 seconds after launch. Enter the world with a character, close the shared stash and press **F8**. If the game reports a missing DLL at startup, check all three filenames and extensions.

### Testing and updates

Tested on Windows x64 with Grim Dawn 1.3.1.2 (Steam build 26655545), DPYes 18p Chinese edition and GDIB 1.3.1.2-bugfix.4. Both mods loaded in one process. The DPS overlay appeared, DPYes recorded a configuration panel visit, and GDIB read the inventory and opened and closed repeatedly. Teleportation, combat data accuracy and item transfers remain untested.

To switch back to one mod, exit the game and replace `x64\winmm.dll` with that mod’s original loader. An updater may overwrite or reject the forwarder. Restore the original loader before updating, then repeat the three-file setup above. Other versions need separate testing.

### How it works and how to build

Grim Dawn imports three timer functions at startup. The forwarder routes `timeGetTime` to DPYes and both `timeBeginPeriod` and `timeEndPeriod` to GDIB. Windows loads the two original DLLs while resolving these imports. The forwarder contains no executable code. Run this command from the repository root in a Visual Studio x64 Native Tools Command Prompt.

```bat
link /dll /machine:x64 /noentry /nodefaultlib /def:winmm.def /out:winmm.dll
```

**v1.0.0 · winmm.dll · SHA-256**

```text
764205027a6f31011ea32d0a4e13945318487161ab608e960d98b15adc8583d4
```
