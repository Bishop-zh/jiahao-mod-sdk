# 专注完成奖励

本例使用 SDK API 1.4.0 的具名 C# 方法与事件常量，游戏须提供匹配版本的 SDK。方法参数的中文说明可在 IDE 提示中查看。

在仓库根目录构建。

```sh
dotnet build examples/managed-focus-reward/FocusRewardMod.csproj -c Release
```

产物为本目录下的 `bin/Release/net8.0/Jiahao.Example.FocusRewardMod.dll`。Mod ID 为 `focus_reward`，仅实现 `Jiahao.ModSdk.IWorkshopMod`。

每收到第三个 `focus_completed` 事件，插件返回 ID 为 `celebrate` 的 `play_action`，以及 ID 为 `hello` 的 `show_dialogue`。可信本地预览将这两个固定 ID 映射到对应表现。

示例声明的能力和游戏模式列表为空。完成计数保存在插件实例中，重新创建实例时重置。示例通过表现命令反馈专注完成，保留存档和钱包状态。
