# 《哞琪牛奶屋》Steam macOS 简体中文补丁

**[下载小赖字体 SC 版补丁 ZIP](https://github.com/chowkayee11/milki-delivery-macos-zh/releases/download/v1.0.4-xiaolai-sc/Milki-Delivery-macOS-XiaolaiSC.zip)** · [查看 Release](https://github.com/chowkayee11/milki-delivery-macos-zh/releases/tag/v1.0.4-xiaolai-sc)

适用于 Steam macOS 正式版 **1.0.4，Build 27170940**。已在该版本从 Steam 启动并确认中文主菜单显示。

## 安装或升级

1. 退出游戏并解压上面的 **补丁 ZIP**。
2. 如果已装旧版汉化，先使用**旧补丁包**的 `02_恢复英文.command` 恢复英文。
3. 双击新版包的 `01_安装简中.command`，看到安装成功后从 Steam 启动游戏。

如果 macOS 拦截双击，可以用终端运行。下面的命令在解压目录中执行。

```bash
/bin/bash ./01_安装简中.command
```

安装器使用 Mac 上的 Python 3，默认查找 Steam 的标准安装路径。如果游戏位于其他 Steam 库，在 Steam 里通过「管理 → 浏览本地文件」找到游戏目录，把包含 `Contents` 的目录传给脚本。

```bash
/bin/bash ./01_安装简中.command "/path/to/Milki Delivery"
```

## 恢复英文

退出游戏后运行**当前补丁包**的 `02_恢复英文.command`。使用自定义目录安装时，恢复也传入同一路径。原版程序集备份保存在游戏目录旁边的隐藏文件夹 `.Milki Delivery.zh-backup`。安装和恢复脚本只处理游戏文件，不写存档。

Steam 更新后若提示文件校验不匹配，可通过「属性 → 已安装文件 → 验证游戏文件的完整性」恢复当前版本的官方文件。

## 从源码构建

`installer/` 包含安装与恢复脚本。`builder/` 包含 Mac 程序集移植代码和差分生成脚本。汉化运行时沿用 JINN v0.7 的插件并作适配，构建需要从原补丁取得其 DLL 和译文。

准备 .NET 8 SDK、Python 3、`bsdiff4`，以及以下输入：

- 本机 Steam 上未打补丁的 Mac 版 1.0.4 游戏程序集。将 `mac_managed` 指向其 `Contents/Resources/Data/Managed`。
- 将原 Windows 补丁中的 `Assembly-CSharp.dll`、`Unity.TextMeshPro.dll` 和 `MilkiChinese.dll` 放在 `build/windows/`，将其 `translations.tsv` 放入 `build/package/payload/`。[JINN 原补丁指南](https://steamcommunity.com/sharedfiles/filedetails/?id=3844691850)
- 将小赖字体 SC v3.126 的比例版 `Xiaolai-Regular.ttf` 和该版本的 `OFL.txt` 放入 `build/package/payload/fonts/`，并把 TTF 文件命名为 `XiaolaiSC-Regular.ttf`。[小赖字体 SC v3.126](https://github.com/lxgw/kose-font/releases/tag/v3.126) · [授权文本](https://github.com/lxgw/kose-font/blob/v3.126/OFL.txt)

在仓库根目录执行：

```bash
mac_managed="$HOME/Library/Application Support/Steam/steamapps/common/Milki Delivery/Contents/Resources/Data/Managed"
dotnet run --project builder/PatchBuilder.csproj -- "$mac_managed" build/windows build/compiled
python3 -m venv .venv
.venv/bin/python -m pip install bsdiff4==1.4.4
.venv/bin/python builder/make_payload.py "$mac_managed" build/compiled build/package/payload
cp -p installer/* build/package/
(cd build/package && zip -r ../Milki-Delivery-macOS-XiaolaiSC.zip .)
```

生成的 ZIP 位于 `build/Milki-Delivery-macOS-XiaolaiSC.zip`。

## 署名

简中译文和原汉化插件来自 JINN v0.7。小赖字体 SC 由 LXGW 发布，采用 SIL OFL 1.1，授权文本随补丁提供。
