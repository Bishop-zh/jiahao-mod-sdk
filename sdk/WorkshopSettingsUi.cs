using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Jiahao.ModSdk;

/// <summary>向官方设置窗口添加持久设置表单、自定义页面，更新控件或覆盖官方控件。需要 host 能力。</summary>
public static class WorkshopSettingsUi
{
    /// <summary>设置 UI 所需的最低 API 版本。</summary>
    public const string ApiVersion = "1.3.0";
    /// <summary>普通设置表面，包含行为、音频和提醒等页面。</summary>
    public const string Settings = "settings";
    /// <summary>设计表面，对应官方显示与语言页 display。</summary>
    public const string Design = "design";
    /// <summary>把页面添加到 Mod 页面选择框。</summary>
    public const string Page = "page";
    /// <summary>向 target 指定的官方页面追加区块。</summary>
    public const string Section = "section";
    /// <summary>在原导航入口替换 target 指定的官方页面。</summary>
    public const string Replace = "replace";
    /// <summary>控件动作事件，包含 surface、id、control_id、action_id、generation。</summary>
    public const string ActionEvent = "settings_ui_action";
    /// <summary>文本提交事件，包含 surface、id、control_id、text、generation。</summary>
    public const string SubmitEvent = "settings_ui_submit";
    /// <summary>开启 NotifyInput 的节点输入事件，含控件身份与按键或指针字段。</summary>
    public const string InputEvent = "settings_ui_input";
    /// <summary>表单设置保存成功事件，包含 setting_id、scope、value。</summary>
    public const string ChangedEvent = "settings_ui_changed";
    /// <summary>表单设置保存失败事件，包含 setting_id、scope、error。</summary>
    public const string ErrorEvent = "settings_ui_error";

    /// <summary>查询可扩展的官方页面、控件和可读写设置，取得各目标 ID 和支持能力。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="surface">注册表面，使用 Settings 或 Design；默认 Settings。</param>
    /// <param name="page">可选的官方页面 ID，用于筛选控件和设置；null 时不筛选。</param>
    /// <param name="offset">从零开始的分页偏移，每页最多八个控件和八项设置；默认零。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 pages、controls、settings、各自总数和 next_offset，末页为 -1。</returns>
    public static WorkshopCommand Targets(string requestId, string surface = Settings, string? page = null, int offset = 0) =>
        WorkshopHost.Request(requestId, "settings_ui.targets", new TargetQuery(surface, page, offset));

    /// <summary>注册强类型控件树页面，或将它追加到、替换到官方设置页。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">当前 Mod 内唯一的页面注册 ID；相同 ID 重新注册会替换已有定义。</param>
    /// <param name="title">页面名称，非空且最多 96 个字符。</param>
    /// <param name="tree">页面根控件；全部节点的 ID 必须唯一，最多 100 节点和八层。</param>
    /// <param name="surface">注册表面，使用 Settings 或 Design；默认 Settings。</param>
    /// <param name="placement">Page 添加页面，Section 追加区块，Replace 重绘官方页面；默认 Page。</param>
    /// <param name="target">Section 或 Replace 的官方目标页面 ID，来自 Targets；Page 时须为空。</param>
    /// <param name="settingIds">通过 WorkshopSettings.Register 声明的 Mod 设置 ID，最多 16 项且不可重复；null 时省略。</param>
    /// <param name="hostSettingIds">来自 Targets 的官方设置 ID，最多 16 项且不可重复；null 时省略。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、surface 和新 generation。</returns>
    public static WorkshopCommand RegisterPage(
        string requestId, string id, string title, WorkshopSettingsControl tree, string surface = Settings,
        string placement = Page, string target = "", IReadOnlyList<string>? settingIds = null,
        IReadOnlyList<string>? hostSettingIds = null) =>
        RegisterPage<WorkshopSettingsControl>(requestId, id, title, tree, surface, placement, target, settingIds, hostSettingIds);

    /// <summary>注册使用现有结构定义的页面；新代码可以选用 WorkshopSettingsControl 重载取得完整字段提示。</summary>
    /// <typeparam name="T">符合作者控件树 schema 的结构类型。</typeparam>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">当前 Mod 内唯一的页面注册 ID；相同 ID 重新注册会替换已有定义。</param>
    /// <param name="title">页面名称，非空且最多 96 个字符。</param>
    /// <param name="tree">页面根控件；全部节点的 ID 必须唯一，最多 100 节点和八层。</param>
    /// <param name="surface">注册表面，使用 Settings 或 Design；默认 Settings。</param>
    /// <param name="placement">Page 添加页面，Section 追加区块，Replace 重绘官方页面；默认 Page。</param>
    /// <param name="target">Section 或 Replace 的官方目标页面 ID，来自 Targets；Page 时须为空。</param>
    /// <param name="settingIds">通过 WorkshopSettings.Register 声明的 Mod 设置 ID，最多 16 项且不可重复；null 时省略。</param>
    /// <param name="hostSettingIds">来自 Targets 的官方设置 ID，最多 16 项且不可重复；null 时省略。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、surface 和新 generation。</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static WorkshopCommand RegisterPage<T>(
        string requestId, string id, string title, T tree, string surface = Settings,
        string placement = Page, string target = "", IReadOnlyList<string>? settingIds = null,
        IReadOnlyList<string>? hostSettingIds = null) =>
        WorkshopHost.Request(requestId, "settings_ui.register_page",
            new PageDefinition<T>(id, title, tree, surface, placement, target, settingIds, hostSettingIds));

    /// <summary>创建由宿主绘制的持久设置表单；至少提供一项 Mod 设置或官方设置。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">当前 Mod 内唯一的页面注册 ID；相同 ID 重新注册会替换已有定义。</param>
    /// <param name="title">页面名称，非空且最多 96 个字符。</param>
    /// <param name="settingIds">通过 WorkshopSettings.Register 声明的 Mod 设置 ID，最多 16 项且不可重复；null 时省略。</param>
    /// <param name="hostSettingIds">来自 Targets 的官方设置 ID，最多 16 项且不可重复；null 时省略。</param>
    /// <param name="surface">注册表面，使用 Settings 或 Design；默认 Settings。</param>
    /// <param name="placement">Page 添加页面，Section 追加区块，Replace 重绘官方页面；默认 Page。</param>
    /// <param name="target">Section 或 Replace 的官方目标页面 ID，来自 Targets；Page 时须为空。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、surface 和新 generation。</returns>
    public static WorkshopCommand RegisterForm(
        string requestId, string id, string title, IReadOnlyList<string>? settingIds = null,
        IReadOnlyList<string>? hostSettingIds = null, string surface = Settings,
        string placement = Page, string target = "") =>
        RegisterPage<object?>(requestId, id, title, null, surface, placement, target, settingIds, hostSettingIds);

    /// <summary>局部更新已有控件的内容、图片或画布，保留输入草稿和焦点。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">本 Mod 已注册的页面 ID。</param>
    /// <param name="controlId">该页面控件树中的目标节点 ID。</param>
    /// <param name="changes">要更新的显示字段，至少填写一项；null 字段保留原值。改结构或尺寸时重新 RegisterPage。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、surface 和新 generation。</returns>
    public static WorkshopCommand UpdateControl(string requestId, string id, string controlId, WorkshopSettingsControlChanges changes) =>
        UpdateControl<WorkshopSettingsControlChanges>(requestId, id, controlId, changes);

    /// <summary>使用现有字段结构局部更新控件；新代码可以选用 WorkshopSettingsControlChanges 重载。</summary>
    /// <typeparam name="T">符合作者控件树局部更新 schema 的结构类型。</typeparam>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">本 Mod 已注册的页面 ID。</param>
    /// <param name="controlId">该页面控件树中的目标节点 ID。</param>
    /// <param name="changes">要更新的显示字段，至少填写一项；null 字段保留原值。改结构或尺寸时重新 RegisterPage。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、surface 和新 generation。</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static WorkshopCommand UpdateControl<T>(string requestId, string id, string controlId, T changes) =>
        WorkshopHost.Request(requestId, "settings_ui.update_control", new { id, control_id = controlId, changes });

    /// <summary>覆盖官方控件的外观、显隐或允许接管的按钮动作，停用 Mod 后恢复。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">当前 Mod 的覆盖注册 ID。</param>
    /// <param name="target">Targets 返回的官方控件 ID。</param>
    /// <param name="spec">至少填写一项受目标支持的覆盖字段；ActionId 仅供 interceptable 为 true 的按钮。</param>
    /// <param name="surface">注册表面，使用 Settings 或 Design；默认 Settings。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、surface 和新 generation。</returns>
    public static WorkshopCommand Override(string requestId, string id, string target, WorkshopSettingsControlOverride spec, string surface = Settings) =>
        WorkshopHost.Request(requestId, "settings_ui.register_override", new { id, surface, target, spec });

    /// <summary>打开官方设置窗口并选中当前 Mod 已注册的页面。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">通过 RegisterPage 或 RegisterForm 注册的页面 ID。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、surface、placement。</returns>
    public static WorkshopCommand Open(string requestId, string id) =>
        WorkshopHost.Request(requestId, "settings_ui.open", new { id });

    /// <summary>读取正式玩家的一项官方设置及其类型和有效范围。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">Targets 返回的官方设置 ID。</param>
    /// <param name="surface">注册表面，使用 Settings 或 Design；默认 Settings。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、page、label、type、value，以及适用的 min、max 或 options。</returns>
    public static WorkshopCommand GetOfficialSetting(string requestId, string id, string surface = Settings) =>
        WorkshopHost.Request(requestId, "settings_ui.host_get", new { id, surface });

    /// <summary>通过官方应用和保存事务修改正式玩家的一项设置。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">Targets 返回的官方设置 ID，值类型必须匹配其定义。</param>
    /// <param name="value">布尔开关值。</param>
    /// <param name="surface">注册表面，使用 Settings 或 Design；默认 Settings。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据返回应用并保存后的官方设置快照，包含 value 和其类型、约束。</returns>
    public static WorkshopCommand SetOfficialSetting(string requestId, string id, bool value, string surface = Settings) =>
        SetOfficialSetting<bool>(requestId, id, value, surface);

    /// <summary>通过官方应用和保存事务修改正式玩家的一项设置。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">Targets 返回的官方设置 ID，值类型必须匹配其定义。</param>
    /// <param name="value">整数值，须符合 Targets 返回的 min 和 max。</param>
    /// <param name="surface">注册表面，使用 Settings 或 Design；默认 Settings。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据返回应用并保存后的官方设置快照，包含 value 和其类型、约束。</returns>
    public static WorkshopCommand SetOfficialSetting(string requestId, string id, int value, string surface = Settings) =>
        SetOfficialSetting<int>(requestId, id, value, surface);

    /// <summary>通过官方应用和保存事务修改正式玩家的一项设置。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">Targets 返回的官方设置 ID，值类型必须匹配其定义。</param>
    /// <param name="value">数值选项，例如 interface_scale；须精确匹配 Targets 返回的 options。</param>
    /// <param name="surface">注册表面，使用 Settings 或 Design；默认 Settings。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据返回应用并保存后的官方设置快照，包含 value 和其类型、约束。</returns>
    public static WorkshopCommand SetOfficialSetting(string requestId, string id, double value, string surface = Settings) =>
        SetOfficialSetting<double>(requestId, id, value, surface);

    /// <summary>通过官方应用和保存事务修改正式玩家的一项设置。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">Targets 返回的官方设置 ID，值类型必须匹配其定义。</param>
    /// <param name="value">文本选项，例如 locale 或 voice_language；须匹配 Targets 返回的 options。</param>
    /// <param name="surface">注册表面，使用 Settings 或 Design；默认 Settings。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据返回应用并保存后的官方设置快照，包含 value 和其类型、约束。</returns>
    public static WorkshopCommand SetOfficialSetting(string requestId, string id, string value, string surface = Settings) =>
        SetOfficialSetting<string>(requestId, id, value, surface);

    /// <summary>使用现有标量结构修改官方设置；布尔、整数、浮点和文本值可以直接选用对应重载。</summary>
    /// <typeparam name="T">官方设置的标量值类型。</typeparam>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">Targets 返回的官方设置 ID。</param>
    /// <param name="value">与官方设置类型和目录约束匹配的布尔、整数、数值或字符串。</param>
    /// <param name="surface">注册表面，使用 Settings 或 Design；默认 Settings。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据返回应用并保存后的官方设置快照，包含 value 和其类型、约束。</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static WorkshopCommand SetOfficialSetting<T>(string requestId, string id, T value, string surface = Settings) =>
        WorkshopHost.Request(requestId, "settings_ui.host_set", new { id, surface, value });

    /// <summary>移除当前 Mod 的页面或官方控件覆盖，并恢复受影响的官方展示。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">要移除的页面或覆盖注册 ID。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含被移除的 id。</returns>
    public static WorkshopCommand Remove(string requestId, string id) =>
        WorkshopHost.Request(requestId, "settings_ui.unregister", new { id });

    /// <summary>分页列出当前 Mod 的设置 UI 注册项。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="offset">从零开始的偏移，范围 0–16，默认零；每页最多八项。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 entries、total、next_offset，末页为 -1。</returns>
    public static WorkshopCommand List(string requestId, int offset = 0) =>
        WorkshopHost.Request(requestId, "settings_ui.list", new { offset });

    /// <summary>注册当前 Mod 的布尔持久设置，供 RegisterForm 或页面 settingIds 引用。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">设置 ID，归当前 Mod 所有。</param>
    /// <param name="label">设置名称，非空且最多 96 个字符。</param>
    /// <param name="value">默认值；保存过的值在注册后继续使用。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、label、type、default 和 value。</returns>
    public static WorkshopCommand RegisterSetting(string requestId, string id, string label, bool value) =>
        WorkshopSettings.Register(requestId, id, label, value);

    /// <summary>注册当前 Mod 的整数持久设置，供 RegisterForm 或页面 settingIds 引用。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">设置 ID，归当前 Mod 所有。</param>
    /// <param name="label">设置名称，非空且最多 96 个字符。</param>
    /// <param name="value">默认值；保存过的值在注册后继续使用。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、label、type、default 和 value。</returns>
    public static WorkshopCommand RegisterSetting(string requestId, string id, string label, int value) =>
        WorkshopSettings.Register(requestId, id, label, value);

    /// <summary>注册当前 Mod 的文本持久设置，供 RegisterForm 或页面 settingIds 引用。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">设置 ID，归当前 Mod 所有。</param>
    /// <param name="label">设置名称，非空且最多 96 个字符。</param>
    /// <param name="value">默认值；保存过的值在注册后继续使用。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、label、type、default 和 value。</returns>
    public static WorkshopCommand RegisterSetting(string requestId, string id, string label, string value) =>
        WorkshopSettings.Register(requestId, id, label, value);

    private sealed record TargetQuery(
        string Surface,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Page,
        int Offset);

    private sealed record PageDefinition<T>(
        string Id, string Title,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] T Tree,
        string Surface, string Placement, string Target,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<string>? SettingIds,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<string>? HostSettingIds);
}

/// <summary>官方控件的外观和动作覆盖。至少设置一个受目标支持的字段，null 字段省略。</summary>
/// <param name="Text">按钮、开关、选择器或标签的文字，最多 160 个字符。</param>
/// <param name="Tooltip">悬停提示，最多 160 个字符。</param>
/// <param name="IconAsset">已声明的内嵌图片 ID，适用于支持图标的按钮、开关、选择器或图片控件。</param>
/// <param name="Visible">是否显示该官方控件。</param>
/// <param name="Enabled">是否启用，适用于按钮、开关、选择器、文本和数字控件。</param>
/// <param name="ActionId">将允许接管的按钮点击通知为此动作 ID；通过 ActionEvent 接收。目标必须支持 interceptable。</param>
public sealed record WorkshopSettingsControlOverride(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Text = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Tooltip = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? IconAsset = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? Visible = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? Enabled = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? ActionId = null);
