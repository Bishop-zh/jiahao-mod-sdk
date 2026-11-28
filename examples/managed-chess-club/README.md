# 棋社助手

本例要求游戏提供 SDK API 1.4.0，并在 `Describe()` 中通过 `WorkshopHost.TypedApiVersion` 声明。方法和参数的中文说明可在 IDE 提示中查看。

这个独立 C# Mod 在嘉豪设置窗口中添加「棋社设置」和「棋社设计」，通过具名 C# 方法和强类型控件演示设置与页面扩展。

- 棋社设置保存开关、整数和昵称，并绑定游戏的「显示台词气泡」选项。昵称按 Enter 提交。
- 棋社设计展示 DLL 内嵌图片和固定画布，「更新设计内容」修改已挂载控件。
- 原「显示与语言」页追加一个棋社区块。
- 原声音页的音效预览按钮变为「棋社设计预览」。点击后，原显示页会换成棋社自定义内容，同时继续提供真实的游戏倍率和语言控件。
- 在官方工坊管理器停用棋社助手后，原显示页和预览按钮恢复。再次启用时，棋社设置从磁盘读回。

示例 ID 为 `settings_ui_demo`。它与同 ID 的本地测试版本共用设置归属。

从仓库根目录构建，使用 .NET 8 SDK 或支持该目标框架的更新 SDK。

```sh
dotnet build examples/managed-chess-club/ChessClubMod.csproj -c Release
```

产物为 `examples/managed-chess-club/bin/Release/net8.0/OddLemon.Example.ChessClubMod.dll`。只需分发此 DLL，图片已经内嵌。先计算批准的文件摘要。

```sh
shasum -a 256 examples/managed-chess-club/bin/Release/net8.0/OddLemon.Example.ChessClubMod.dll
```

Windows PowerShell 可使用 `Get-FileHash -Algorithm SHA256`。在支持这些接口的嘉豪版本中选择 DLL，并批准该文件的 SHA-256。源码开发者可在游戏仓库中运行以下命令，将两个占位值替换为 DLL 的绝对路径和刚计算的摘要。

```sh
scripts/launch_jiahao_latest.sh --restart -- --trusted-workshop-mods \
  "--workshop-plugin=<absolute-path-to-dll>" \
  "--workshop-sha256=<approved-sha256>"
```

宿主需要提供 SDK API 1.4.0 及其对应的具名方法。实际支持情况取决于安装的游戏版本。启动后自动打开棋社设置，也可以通过设置页头的 Mod 选择框切换页面。

`mod_loaded` 依次注册设置和页面，每步等待 `host_result`。点击通过 `settings_ui_action` 进入 C#，保存成功和失败分别通过 `settings_ui_changed`、`settings_ui_error` 更新页面状态。设置保存由宿主完成，新增页面和覆盖在 Mod 停用时由宿主清理。参见[设置与设计 API](../../host-api.md#authoring-settings-and-display-pages)。

`assets/chess.jpg` 是供本示例使用的棋盘插图，随项目嵌入。
