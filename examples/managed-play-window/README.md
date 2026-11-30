# 夜场牌局示例

这是独立玩法窗口的 SDK 联调样例。使用实现 `canvas_window` 协议的嘉豪测试构建，打开「HOHO 棋牌 → 夜场牌局」，点击手牌后出牌或弃牌。窗口计时每秒更新一次，重开窗口生成新会话。

```sh
dotnet build examples/managed-play-window/PlayWindowMod.csproj -c Release
```

产物为 `bin/Release/net8.0/Jiahao.Example.PlayWindowMod.dll`。Mod ID 为 `canvas_window_table`。按照[工坊打包说明](../../README.md#打包到-steam-创意工坊)批准和加载插件 DLL。样例要求拟议的 API `1.5.0`，游戏侧依赖见[宿主协议](../../host-extensions.md#canvas-window)。

在 Steam 测试构建上验证以下路径。

- 初次点击后居中打开，画布同时出现标题、提示、五张手牌和三个按钮。连续点击入口只聚焦原窗口，选牌和计时继续。
- 拖动改变尺寸后点击第一张、最后一张手牌和出弃牌按钮。把桌宠和菜单放在副屏再打开，覆盖 100% 和较高的系统缩放。
- 关窗后观察输入和计时事件停止。重开时确认计时及手牌重置，旧会话请求无法修改新牌桌。停用 Mod 时验证窗口和入口一并回收。
