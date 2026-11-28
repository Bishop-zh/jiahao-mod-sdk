# 宿主方法补丁

本例使用 SDK API 1.4.0 的具名 C# 方法与事件常量，游戏须提供匹配版本的 SDK。方法参数的中文说明可在 IDE 提示中查看。

这个独立可信插件修改 SDK 创建的本地二十一点牌桌的庄家策略和获胜赔付，并修饰作者气泡方法接收的文本。加载时，将此 DLL 与使用相应服务的 Mod 一起选择。

```sh
dotnet build examples/managed-method-patches/MethodPatchesMod.csproj -c Release
```

在实现 `IWorkshopMod` 的同一个类上实现 `IWorkshopMethodPatches`，并声明 `patches` 能力。宿主按依赖顺序调用 `Before`、`Replace` 和 `After`。`Before` 结果提供完整的参数对象。`Replace` 结果提供完整的结果对象，并跳过原方法。`After` 结果替换当前结果。返回 `WorkshopMethodOutcome.Pass` 可保留当前值，`Set` 会将对象属性名序列化为 snake_case。

通过 `patches.catalog` 查询支持的方法名和 schema。`patches.status` 提供当前 Mod 被拒绝补丁的说明。补丁失败或值无效时，宿主保留此前的有效值，并撤销当前实例的该方法阶段。重新加载会创建新实例。停用包时，宿主同时撤销它和依赖它的包所提供的补丁。

当前方法包括 `blackjack.dealer_should_hit.v1`、`blackjack.hand_payout.v1` 和 `workshop.bubble_text.v1`。它们处理复制后的 JSON 值，真实场景和事务对象由宿主管理。二十一点方法影响通过 `games.start` 创建的本地牌桌。
