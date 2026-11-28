# 社区售货台

本例要求游戏提供 SDK API 1.4.0，并在 `Describe()` 中通过 `WorkshopHost.TypedApiVersion` 声明。方法和参数的中文说明可在 IDE 提示中查看。

这个 C# Mod 注册收藏品和货架，用社区钱包结算，在自己的库存窗口显示购买数量。库存窗口同时演示 `window_action` 和 `menu_action`。

使用 .NET 8 SDK 或具备对应目标框架支持的更新 SDK 构建。

```sh
dotnet build examples/managed-community-counter/CommunityCounterMod.csproj -c Release
```

在支持 `host` capability 的本地游戏中批准生成的 `Jiahao.Example.CommunityCounterMod.dll`，然后从「玩」菜单打开「社区售货台」。重新打开玩法后仍可读取库存。通过 `WorkshopInventory`、`WorkshopShop`、`WorkshopWindows` 和 `WorkshopMenu` 的具名方法提交操作，在 `host_result` 中继续处理。参见[宿主 API](../../host-api.md)。
