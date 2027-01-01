# 《哞琪牛奶屋》Mac 简体中文补丁

[**点这里下载补丁 ZIP**](https://github.com/chowkayee11/milki-delivery-macos-zh/releases/download/v1.0.4-xiaolai-sc-quest-choice-fix/Milki-Delivery-macOS-XiaolaiSC-QuestChoiceFix.zip)

适用于 Steam 上的 Mac 正式版 **1.0.4（Build 27170940）**。已经在 Steam 正常安装过游戏的话，按下面几步就能装补丁。通过 Release 下载要选 **Milki-Delivery-macOS-XiaolaiSC-QuestChoiceFix.zip**。

## 第一次安装

1. **退出游戏。** 如果游戏开着，在游戏主菜单点「退出游戏」，或按 **⌘Q**。Steam 可以继续开着。
2. **下载并解压。** 点上面的下载链接，在访达左侧点「下载」，找到 `Milki-Delivery-macOS-XiaolaiSC-QuestChoiceFix.zip`，双击解压。打开解压后的文件夹。
3. **运行安装脚本。** 在解压后的文件夹里双击 `01_安装简中.command`。终端会自动打开，看到「简中补丁已安装」后就可以关闭终端。
4. **打开游戏。** 回到 Steam，点「库」→「哞琪牛奶屋 / Milki Delivery」→「开始游戏」。主菜单出现「开始游戏」「设置」等中文按钮，就说明安装成功。

> **已经装过旧版简中补丁？** 先退出游戏，打开**旧补丁**的解压文件夹，运行旧包里的 `02_恢复英文.command`。看到「英文原版已恢复」后，再从上面的第 2 步开始装新版。任务匹配修复版可从[上一版 Release](https://github.com/chowkayee11/milki-delivery-macos-zh/releases/tag/v1.0.4-xiaolai-sc-quest-fix)重新下载。最初的小赖字体 SC 版可从[旧版 Release](https://github.com/chowkayee11/milki-delivery-macos-zh/releases/tag/v1.0.4-xiaolai-sc)重新下载。

## 双击安装脚本没打开怎么办？

1. 按 **⌘空格**，输入「终端」，按 **回车**打开。
2. 在终端输入 `/bin/bash`，然后按**一次空格**。先别按回车。
3. 从访达把解压后的 `01_安装简中.command` 拖进终端窗口，终端会自动填入文件路径。
4. 按 **回车**。看到「简中补丁已安装」后回 Steam 启动游戏。

恢复脚本也可以用同样的方法运行，把拖入的文件换成 `02_恢复英文.command` 即可。

## 装不上时看这里

- **提示“请退出游戏”**：用 **⌘Q** 完全退出游戏，再运行安装脚本。
- **提示“找不到 Steam 游戏的 Managed 目录”**：游戏可能装在另一个硬盘。在 Steam 库里右键该游戏，选「管理」→「浏览本地文件」。在访达里按 **⌘↑** 返回上一级，找到刚才打开的游戏文件夹，通常叫 `Milki Delivery`。按上面的终端方法拖入安装脚本，**先不按回车**，再按一次空格，把整个游戏文件夹也拖进终端，最后按回车。
- **提示“与已验证的 Build 27170940 不匹配”**：先看是否仍装着旧补丁。如果 Steam 已更新到其他版本，本补丁只适配 **1.0.4 / Build 27170940**。如果版本正确但游戏文件被改过，可以在 Steam 库里右键游戏，选「属性」→「已安装文件」→「验证游戏文件的完整性」，修复后再试。
- **提示需要命令行开发者工具**：这是 macOS 为系统 Python 弹出的提示。点「安装」，等工具安装完成后，再运行补丁脚本。

## 想换回英文

先退出游戏，再打开**小赖字体 SC 版补丁**的解压文件夹，双击 `02_恢复英文.command`。看到「英文原版已恢复」后，从 Steam 重新启动。若安装时手动指定了游戏文件夹，恢复时按同样方法把该文件夹传给恢复脚本。

安装和恢复脚本不写游戏存档。原版文件备份保存在 Steam 游戏目录旁的隐藏文件夹 `.Milki Delivery.zh-backup`。

## 这版修了什么

补齐「米尔琪的温馨之家」的帮忙状态，并修复送优玛奶奶回家的选项因换行写法导致的漏译。

任务页会在整段查表失败后尝试翻译带进度数字的目标，以及由多句拼接的线索。进度、加粗和换行会保留。若拆出的任一句缺少译文，整段仍显示英文。

## 从源码构建

`installer/` 包含安装与恢复脚本。`builder/` 包含 Mac 程序集移植代码和差分生成脚本。汉化运行时沿用 JINN v0.7 的插件并作适配，构建需要从原补丁取得其 DLL 和译文。

准备 .NET 8 SDK、Python 3、`bsdiff4`，以及以下输入：

- 本机 Steam 上未打补丁的 Mac 版 1.0.4 游戏程序集。将 `mac_managed` 指向其 `Contents/Resources/Data/Managed`。
- 将原 Windows 补丁中的 `Assembly-CSharp.dll`、`Unity.TextMeshPro.dll` 和 `MilkiChinese.dll` 放在 `build/windows/`，将其 `translations.tsv` 放入 `build/package/payload/`。[JINN 原补丁指南](https://steamcommunity.com/sharedfiles/filedetails/?id=3844691850)
- 将小赖字体 SC v3.126 的比例版 `Xiaolai-Regular.ttf` 和该版本的 `OFL.txt` 放入 `build/package/payload/fonts/`，并把 TTF 文件命名为 `XiaolaiSC-Regular.ttf`。[小赖字体 SC v3.126](https://github.com/lxgw/kose-font/releases/tag/v3.126) · [授权文本](https://github.com/lxgw/kose-font/blob/v3.126/OFL.txt)

在仓库根目录执行：

```bash
mac_managed="$HOME/Library/Application Support/Steam/steamapps/common/Milki Delivery/Contents/Resources/Data/Managed"
csc="$(dotnet --list-sdks | awk -F '[][]' '/^8\./ {split($1, parts, " "); path=$2 "/" parts[1] "/Roslyn/bincore/csc.dll"} END {print path}')"
dotnet exec "$csc" -nologo -nostdlib -target:library -optimize+ \
  -out:build/QuestText.dll -r:"$mac_managed/mscorlib.dll" \
  -r:"$mac_managed/System.dll" -r:build/windows/MilkiChinese.dll builder/QuestText.cs
dotnet run --project builder/PatchBuilder.csproj -- "$mac_managed" build/windows build/compiled build/QuestText.dll
python3 -m venv .venv
.venv/bin/python -m pip install bsdiff4==1.4.4
.venv/bin/python builder/make_payload.py "$mac_managed" build/compiled build/package/payload
cp -p installer/* build/package/
(cd build/package && zip -r ../Milki-Delivery-macOS-XiaolaiSC-QuestChoiceFix.zip .)
```

生成的 ZIP 位于 `build/Milki-Delivery-macOS-XiaolaiSC-QuestChoiceFix.zip`。

## 署名

简中译文和原汉化插件来自 JINN v0.7。小赖字体 SC 由 LXGW 发布，采用 SIL OFL 1.1，授权文本随补丁提供。
