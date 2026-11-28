# 背包社区页

本例要求游戏提供 SDK API 1.4.0，并在 `Describe()` 中通过 `WorkshopHost.TypedApiVersion` 声明。方法和参数的中文说明可在 IDE 提示中查看。

这个独立 C# hook 在 Mod 启用时注册背包窗口中的「社区手记」。玩家打开背包，点击窗口标题栏中的「Mod」，即可进入该页。页面的按钮和输入回调运行在 C# 中，更新同一个官方窗口里的作者内容。

```sh
dotnet build examples/managed-official-panel/OfficialPanelMod.csproj -c Release
```

构建需要 .NET 8 SDK 或具备对应目标框架支持的更新 SDK。在匹配版本的游戏中显式选择生成的 `Jiahao.Example.OfficialPanelMod.dll` 并批准它的 SHA-256，启用后注册生效。停用 Mod 会移除页面及其窗口入口。

示例通过 `mod_loaded` 注册，通过 `host_result` 确认，然后使用 `window_extension_action` 和 `window_extension_submit` 处理控件。名称和计数保留在本次 C# 实例中。参见[宿主 API](../../host-api.md)。
