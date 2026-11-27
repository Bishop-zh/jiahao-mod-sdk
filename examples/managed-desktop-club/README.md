# 棋社桌面助手

这个独立 C# Mod 演示菜单和桌宠界面的公开扩展接口。启用后，嘉豪的右键菜单、快捷按钮、状态面板和悬停名牌会出现棋社内容。

- 右键主菜单新增「棋社助手」，其中「查看与管理」包含第二层子菜单。HOHO 菜单里也会出现「棋社」。
- 点击桌宠旁的棋盘按钮或菜单里的「记录一次互动」，会更新「棋社互动」状态行和名牌副标题。
- 「查看正式状态」读取官方豪逸、刀乐和豪格，并通过嘉豪气泡展示。首次加载时也会读取豪逸，显示为「豪逸快照」。
- 官方对话按钮使用棋盘图标与自定义提示，点击后仍执行游戏的对话动作。
- 悬停在桌宠上方时，名牌显示棋社 Logo 和副标题。官方豪格继续显示。
- 从官方工坊管理器停用 Mod 后，菜单、快捷按钮和状态行会移除，官方对话按钮与名牌恢复。

互动计数保留在当前 Mod 实例中，停用后重新启用会从零开始。「豪逸快照」在加载或选择「查看正式状态」时刷新。

从仓库根目录构建，需要 .NET 8 SDK 或支持此目标框架的更新 SDK。

```sh
dotnet build examples/managed-desktop-club/DesktopClubMod.csproj -c Release
```

生成的插件为 `examples/managed-desktop-club/bin/Release/net8.0/OddLemon.Example.DesktopClubMod.dll`。项目在构建时嵌入现有棋社助手示例的棋盘插图，运行时只需分发插件 DLL。

计算准确的文件摘要后，在兼容的嘉豪版本中选择 DLL，并批准对应的 SHA-256。源码开发者可在游戏仓库里按以下方式启动，将占位值替换为自己的 DLL 绝对路径和摘要。

```sh
scripts/launch_jiahao_latest.sh --restart -- --trusted-workshop-mods \
  "--workshop-plugin=<absolute-path-to-dll>" \
  "--workshop-sha256=<approved-sha256>"
```

宿主须同时提供 SDK 1.3 的 `menu.register_tree` 和 `pet_ui.*` 接口。运行支持情况以实际游戏版本为准。

`mod_loaded` 逐项注册菜单和界面，每一步等待 `host_result`。`menu_action` 和 `pet_ui_action` 根据所属菜单或按钮分发到 C#，再通过相同注册 ID 更新状态行与名牌。资源通过 `WorkshopAsset` 声明，宿主负责解码、排版、缩放和停用清理。

本例使用共享名牌样式。自定义 `Title` 时还须提供 `CharacterId`，该称号只在同一 Mod 拥有的 SDK 角色处于启用状态时显示。共享样式可提供 Logo、副标题、底图与强调色。

参见[菜单树接口](../../host-api.md#menu-trees)和[桌宠界面接口](../../host-api.md#desktop-pet-ui)。
