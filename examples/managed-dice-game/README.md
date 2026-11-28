# 骰子小游戏

本例使用 SDK API 1.4.0 的具名 C# 方法与事件常量，游戏须提供匹配版本的 SDK。方法参数的中文说明可在 IDE 提示中查看。

在仓库根目录构建。

```sh
dotnet build examples/managed-dice-game/DiceGameMod.csproj -c Release
```

产物为本目录下的 `bin/Release/net8.0/Jiahao.Example.DiceGameMod.dll`。Mod ID 为 `dice_game`，仅实现 `Jiahao.ModSdk.IWorkshopMod`。

`mode_start` 重置轮次和分数，显示五次掷骰挑战，启动五秒提示计时器和 10 Hz 画布标记。选择 `roll` 会掷出一枚骰子，更新分数和进度，五次后结束。新的最高分通过 `save_set` 保存，已有存档通过宿主事件快照读入。

玩法从 `mode_start` 的 `random_seed` 字段初始化 .NET 随机数生成器。该字段使用区域设置无关的有符号 Int32 字符串格式，缺失或无效时使用零。每次掷骰只推进一次随机数生成器，界面计时器和刷新保持重放序列稳定。

每次 `mode_start` 都重置运行时轮次和分数，`best` 通过宿主存储跨次保留。插件通过 SDK 命令与宿主交互。
