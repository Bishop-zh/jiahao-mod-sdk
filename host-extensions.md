# 宿主扩展协议草案 · SDK API 1.5.0

本页约定独立画布窗口、画面特效实例和宿主配置组的请求、回执和生命周期。SDK 构建包含客户端调用，游戏测试构建负责执行。`WorkshopHost.ApiVersion15` 是这组接口拟议的最低宿主版本。宿主实现并启用操作后，才在 `mod.operations` 和 `mod.validate_request` 中报告支持。测试构建可以按操作分批开放，Mod 可先检查自己需要的操作。

各操作沿用 [host_request / host_result](host-api.md#requests-and-results)，需声明 `host`，并用 `WorkshopHost.TryReadResult` 读取回执。成功时 `data` 为本页定义的 JSON 对象。失败时回传错误码和空 `data`，已应用状态保持原样。窗口、效果 ID 沿用 `window.open` 的格式，按当前 Mod 隔离。宿主从请求上下文确定 Mod 身份。事件 `Fields` 中的布尔值一律为 `true` 或 `false`，整数和有限小数使用与语言无关的格式。

<a id="canvas-window"></a>

## 独立画布窗口

普通 Mod 可从菜单、桌宠快捷按钮或它自己的其他事件调用 `WorkshopCanvasWindows.Open(...)`，用于玩法、资源预览或交互工具。打开和绘制另需 `canvas`，含 `canvas_image` 时另需 `images`，启停计时另需 `timers`。夜场牌局从 `hoho` 分区的 `menu_action` 打开。

| 操作 | 参数 | 成功的 `data` |
| --- | --- | --- |
| `canvas_window.open` | `id`、`title`、`preferred_size`、`minimum_size`。尺寸对象为 `{ "width": 920, "height": 660 }` 一类的尺寸对 | 布局快照，另含 `focused_existing`（布尔值） |
| `canvas_window.draw` | `id`、`session_id`、`layout_revision`、`commands` | `window_id`、`session_id`、`layout_revision` |
| `canvas_window.set_ticks` | `id`、`session_id`、`frequency_hz`。整数 `1–30` 启用，`0` 停止 | `window_id`、`session_id`、实际 `frequency_hz` |
| `canvas_window.close` | `id`、`session_id` | 已关闭的 `window_id`、`session_id` |

布局快照包含字符串 `window_id`、`session_id` 和正整数 `content_width`、`content_height`、`layout_revision`。内容尺寸是实际画布可绘制区域的逻辑单位，不含标题栏和边框。打开时 `layout_revision` 从 `1` 开始。内容尺寸或有效缩放改变时递增。会话 ID 是当前打开期的宿主令牌，同 ID 关窗重开后签发新令牌。

- 标题最多 128 个 UTF-8 字节。请求尺寸的宽高各为 `1–4096` 的整数，最小尺寸的每轴不得超过推荐尺寸。每个 Mod 最多四个独立画布窗口。`open` 根据触发入口所在显示器的可用工作区和有效缩放计算首屏尺寸并居中。缺少入口上下文时使用桌宠所在显示器。工作区装不下最小尺寸时，将最小逻辑布局等比缩小到可放下的物理区域，保证窗口能够完全显示。
- 同 ID 已打开时聚焦原窗口并返回当前布局和会话，`focused_existing=true`。保留原窗口的几何、画布和计时状态。新窗口先发送布局回执，并在首次有效绘制后显示，避免首屏闪出空窗口。关闭、停用或卸载时释放画布和计时器。对旧会话的排队命令回传 `stale_session`。
- `commands` 为最多 64 项的 `WorkshopCanvas` 命令数组，每项沿用现有 `{ "kind": "…", "id": "…", "value": "…" }` 结构和 `value` 编码。允许 `canvas_clear`、`canvas_rect`、`canvas_text`、`canvas_image`，同 ID 后绘制的图元覆盖原图元。宿主复用现有格式、颜色、资源和数量校验。坐标上限采用当前布局尺寸。整批验证通过后再应用，旧布局回传 `stale_layout`。
- 窗口每次启用计时从 `elapsed=0` 开始。启用期间相同频率请求保持计时进度，改频也保留累计时间。窗口首次绘制前暂停发送计时事件。每个窗口的输入、计时和绘制按自己的会话处理。

订阅下表事件后，宿主先交付 `open` 回执，再交付该会话的后续事件。所有事件携带 `window_id`、`session_id`。关窗后丢弃该会话尚未交付的输入、计时和缩放事件。正常关窗报告一次关闭事件，Mod 停用或卸载期间直接回收。

| 事件 | 附加字段 |
| --- | --- |
| `canvas_window_resized` | `content_width`、`content_height`、`layout_revision`。新布局的首次输入前先发送这个事件 |
| `canvas_window_pointer` | `layout_revision`、`action`（`left`、`right`、`middle`）、`pressed`、`x`、`y`。坐标以画布左上角为原点，使用与绘制共用的逻辑单位。当前布局版本画面未就绪时暂停转发点击 |
| `canvas_window_tick` | `delta`、`elapsed`（有限非负数，单位为秒） |
| `canvas_window_closed` | `reason`（`requested` 或 `dismissed`） |

请求校验至少区分 `invalid_arguments`、`limit_reached`、`stale_session`、`stale_layout`。样例见[夜场牌局](examples/managed-play-window/README.md)。

<a id="visual-effect"></a>

## 画面特效实例

| 操作 | 参数 | 成功的 `data` |
| --- | --- | --- |
| `visual_effect.list_templates` | `offset`，默认 `0` | `templates`、`total`、`next_offset`（末页 `-1`），每页最多八项 |
| `visual_effect.list_instances` | `offset`，默认 `0` | 当前 Mod 的 `instances`（实例快照数组）、`total`、`next_offset`（末页 `-1`），每页最多八项 |
| `visual_effect.create` | `id`、`template`、`target`、`parameters`（键值对象，省略时使用默认参数） | 实例快照，`enabled=false` |
| `visual_effect.set_enabled` | `id`、`enabled` | 应用后的实例快照，快捷按钮按实际 `enabled` 更新 |
| `visual_effect.update_parameters` | `id`、`parameters`（非空参数补丁） | 校验并应用后的实例快照 |
| `visual_effect.remove` | `id` | `id` |

模板描述包含 `id`、`label`、`targets`（稳定层 ID 数组）、`parameters`（以参数名为键的描述对象）。描述对象包含 `type`、`default`，数值参数还包含 `min` 和 `max`。实例快照包含 `id`、`template`、`target`、补全默认值后的 `parameters`、`enabled`。模板和目标层由宿主提供，Mod 通过目录发现。参数类型为 `bool`、`integer`、`number`、`color`。新模板通过增加目录条目开放。

首版用以下两个模板验证实例创建、合成和自定义快捷按钮。

| 模板 ID | 样例参数 | 验收行为 |
| --- | --- | --- |
| `film` | `strength`、`grain`、`vignette`、`light_leak`（`0–1`），`temperature`（`-1–1`） | 后处理仅采样授权的嘉豪渲染层，输出保留源 Alpha。桌面和其他应用窗口保持原样，菜单与快捷栏可点击 |
| `pixel_rain` | `density`、`trail`（`0–1`），`speed`（`1–2000` 逻辑单位/秒），`direction`（`0–360` 度，`0` 向下、`90` 向右），`color`（`#RRGGBB` 或 `#RRGGBBAA`） | 粒子实例拥有独立参数、开关和资源，由目标层合成。官方像素雨继续使用自己的实例 |

宿主验证目标层、参数类型、范围及实例预算。创建同 Mod 的重复 ID 返回 `duplicate_id`。查询和操作均限于当前 Mod 的实例，未知 ID 返回 `unknown_effect`。参数更新先对合并后的参数完整校验，再更新该实例。未指定的参数和实例开关保留原值。启用冲突返回 `effect_conflict`，保留之前的生效状态。停用或卸载 Mod 时回收该 Mod 的实例和快捷按钮。按钮沿用 `WorkshopPetUi.RegisterQuickButton` 和 `pet_ui_action`。示例调用 `WorkshopVisualEffects.Create("new_film", "retro", "film", layerId, new Dictionary<string, object> { ["grain"] = 0.4 })`，其中 `layerId` 来自模板目录。玩家点击自定义按钮后调用 `SetEnabled`，收到成功回执才更新 Mod 的开关状态。

<a id="host-settings"></a>

## 宿主配置组

宿主可以登记与一个业务行为对应的一组设置，统一声明字段类型、范围、可选项和覆盖策略。Mod 可以先读取目录，再读取配置生效值和宿主状态。对于联动字段，宿主在收到一次请求后校验整个候选配置并统一应用。目录由宿主定义，新增配置组沿用相同的 SDK 调用。

| 操作 | 参数 | 成功的 `data` |
| --- | --- | --- |
| `host_settings.list_groups` | `offset`，默认 `0` | 当前 Mod 可见的 `groups`（组描述数组）、`total`、`next_offset`（末页 `-1`），每页最多八项 |
| `host_settings.list_options` | `group`、`field`、`offset`（默认 `0`） | `options`（每项含字符串 `id`、`label`）、`total`、`next_offset`（末页 `-1`），每页最多八项 |
| `host_settings.get_group` | `group` | 当前配置组快照 |
| `host_settings.apply_override` | `group`、`values`（非空字段补丁） | 校验并应用后的配置组快照 |
| `host_settings.clear_override` | `group` | 释放调用 Mod 的覆盖后的配置组快照 |

组描述包含 `id`、`label`、`write_policy`（`read_only` 或 `session_override`）、`requires_user_approval`、`fields` 和 `state_fields`。`fields` 和 `state_fields` 都以字段 ID 为键。

- 字段描述含 `label`、`type`。`type` 为 `bool`、`integer`、`number`、`string`、`option`、`option_list`。整数及数值字段提供 `min`、`max`。字符串字段可给出 `max_length`。`option` 与 `option_list` 通过 `list_options` 获取选项。列表字段提供 `min_items`、`max_items`，值为有序、去重的选项 ID 数组。`state_fields` 可提供 `nullable`，始终由宿主写入。
- 快照包含 `group`、`values`（当前生效值对象）、`state`（只读状态对象）以及 `owner`（`official`、`self`、`other`，相对于调用 Mod）。配置生效值或状态变化时，向能查询该组且订阅了 `host_settings_changed` 的活动 Mod 发送事件，字段为 `group`。Mod 可以重新读取最新快照。
- `apply_override` 合并当前值与字段补丁，由宿主校验字段权限、完整候选值和跨字段约束，再一次性应用。`session_override` 按配置组为单一 Mod 授予控制权。宿主根据组策略处理玩家首次授权。预览接口可用 `read_only` 组开放。组存在另一个覆盖拥有者时回传 `override_in_use`。需要玩家授权时回传 `approval_required`，无效字段或值回传 `invalid_arguments`，只读组回传 `read_only`，不可访问的组回传 `unknown_group`。
- `clear_override` 在组由官方控制时返回当前快照，在组由调用 Mod 控制时释放其覆盖，在组由另一 Mod 控制时返回 `override_in_use`。Mod 停用、卸载或游戏会话结束时，宿主释放其覆盖。玩家正式设置独立持久化。释放覆盖后重新应用玩家当前的正式设置。

### 豪情轮换接入示例

游戏把 `haoqing` 登记为 `session_override` 配置组，首次覆盖由玩家授权。`entry_ids` 是有序 `option_list`，可选条目由 `list_options` 返回。`interval_seconds` 是整数，范围和名单长度由组目录报告。只读状态字段为 `current_entry_id`（没有确认发布的条目时为 `null`）和 `publication_status`（`pending`、`published`、`offline` 或 `failed`）。宿主把合并且校验通过的名单和间隔交给现有的 Steam 豪情轮换控制器。`published` 表示宿主侧发布成功。好友端在另一 Steam 账号上验收可见性和轮换。

```csharp
return [WorkshopHostSettings.ApplyOverride("set_rotation", "haoqing", new Dictionary<string, object>
{
    ["entry_ids"] = selectedEntryIds,
    ["interval_seconds"] = selectedIntervalSeconds
})];
```
