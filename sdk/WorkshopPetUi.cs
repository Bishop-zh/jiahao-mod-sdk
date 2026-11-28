using System.Text.Json.Serialization;

namespace Jiahao.ModSdk;

/// <summary>为宿主桌宠添加控件或自定义外观。</summary>
public static class WorkshopPetUi
{
    /// <summary>这些桌宠界面操作所需的最低 API 版本。</summary>
    public const string ApiVersion = "1.3.0";
    /// <summary>作者快捷按钮的点击事件名。</summary>
    public const string ActionEvent = "pet_ui_action";
    /// <summary>快捷按钮区域标识。</summary>
    public const string QuickButton = "quick_button";
    /// <summary>状态行区域标识。</summary>
    public const string StatusRow = "status_row";
    /// <summary>头顶名牌区域标识。</summary>
    public const string Nameplate = "nameplate";

    /// <summary>添加或更新一个桌宠快捷按钮。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">本 Mod 在该界面区域中的注册 ID，相同 ID 再次注册会更新已有内容。</param>
    /// <param name="spec">按钮标签、动作 ID、提示、图标和启用状态。</param>
    /// <returns>请求命令。host_result 成功数据包含 surface、id 和新的 generation。</returns>
    public static WorkshopCommand Register(string requestId, string id, WorkshopPetButton spec) =>
        Register(requestId, QuickButton, id, spec);

    /// <summary>修改一个普通官方快捷按钮的外观。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">本 Mod 在该界面区域中的注册 ID，相同 ID 再次注册会更新已有内容。</param>
    /// <param name="spec">官方目标按钮、提示和图标；至少设置提示或图标。</param>
    /// <returns>请求命令。host_result 成功数据包含 surface、id 和新的 generation。</returns>
    public static WorkshopCommand Register(string requestId, string id, WorkshopPetButtonStyle spec) =>
        Register(requestId, QuickButton, id, spec);

    /// <summary>向桌宠状态面板添加或更新一条状态行。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">本 Mod 在该界面区域中的注册 ID，相同 ID 再次注册会更新已有内容。</param>
    /// <param name="spec">状态标签、显示值、图标和强调色。</param>
    /// <returns>请求命令。host_result 成功数据包含 surface、id 和新的 generation。</returns>
    public static WorkshopCommand Register(string requestId, string id, WorkshopPetStatusRow spec) =>
        Register(requestId, StatusRow, id, spec);

    /// <summary>添加或更新桌宠头顶名牌的内容和样式。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">本 Mod 在该界面区域中的注册 ID，相同 ID 再次注册会更新已有内容。</param>
    /// <param name="spec">副标题、图片和配色；自定义称号需指定本 Mod 的角色 ID。</param>
    /// <returns>请求命令。host_result 成功数据包含 surface、id 和新的 generation。</returns>
    public static WorkshopCommand Register(string requestId, string id, WorkshopPetNameplate spec) =>
        Register(requestId, Nameplate, id, spec);

    /// <summary>在桌宠旁添加或更新作者快捷按钮，点击后向 Mod 发送 pet_ui_action。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 的快捷按钮 ID，相同 ID 再次注册会更新已有按钮。</param>
    /// <param name="spec">按钮标签、动作 ID、提示、图标和启用状态。</param>
    /// <returns>请求命令。host_result 成功数据包含 surface、id 和新的 generation。</returns>
    public static WorkshopCommand RegisterQuickButton(string requestId, string id, WorkshopPetButton spec) =>
        Register(requestId, id, spec);

    /// <summary>覆盖普通官方快捷按钮的提示或图标，点击时继续执行官方动作。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 的按钮外观注册 ID，使用 RemoveQuickButton 撤销。</param>
    /// <param name="spec">官方按钮目标和外观，提示和图标至少指定一项。</param>
    /// <returns>请求命令。host_result 成功数据包含 surface、id 和新的 generation。</returns>
    public static WorkshopCommand OverrideOfficialButton(string requestId, string id, WorkshopPetButtonStyle spec) =>
        Register(requestId, id, spec);

    /// <summary>向桌宠状态面板添加或更新一条只读状态行。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 的状态行 ID，相同 ID 再次注册会更新已有状态行。</param>
    /// <param name="spec">状态标签、显示值，以及可选图标和强调色。</param>
    /// <returns>请求命令。host_result 成功数据包含 surface、id 和新的 generation。</returns>
    public static WorkshopCommand RegisterStatusRow(string requestId, string id, WorkshopPetStatusRow spec) =>
        Register(requestId, id, spec);

    /// <summary>添加或更新桌宠悬停名牌的副标题、Logo、底图、配色或自定义角色称号。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 的名牌注册 ID，相同 ID 再次注册会更新已有名牌。</param>
    /// <param name="spec">名牌内容，至少指定一项文字、图片或配色，自定义称号需同时指定本 Mod 的角色 ID。</param>
    /// <returns>请求命令。host_result 成功数据包含 surface、id 和新的 generation。</returns>
    public static WorkshopCommand RegisterNameplate(string requestId, string id, WorkshopPetNameplate spec) =>
        Register(requestId, id, spec);

    /// <summary>移除作者快捷按钮，或撤销普通官方按钮的外观覆盖。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 的快捷按钮或官方按钮外观注册 ID。</param>
    /// <returns>请求命令。host_result 成功数据包含 surface 和 id。</returns>
    public static WorkshopCommand RemoveQuickButton(string requestId, string id) => Unregister(requestId, QuickButton, id);

    /// <summary>从桌宠状态面板移除作者状态行。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 的状态行注册 ID。</param>
    /// <returns>请求命令。host_result 成功数据包含 surface 和 id。</returns>
    public static WorkshopCommand RemoveStatusRow(string requestId, string id) => Unregister(requestId, StatusRow, id);

    /// <summary>撤销当前 Mod 的名牌注册并恢复宿主选定的名牌。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 的名牌注册 ID。</param>
    /// <returns>请求命令。host_result 成功数据包含 surface 和 id。</returns>
    public static WorkshopCommand RemoveNameplate(string requestId, string id) => Unregister(requestId, Nameplate, id);

    /// <summary>移除指定的桌宠界面注册项并恢复宿主展示。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="surface">界面区域，使用 QuickButton、StatusRow 或 Nameplate 常量。</param>
    /// <param name="id">本 Mod 在该区域中的注册 ID。</param>
    /// <returns>请求命令。成功数据包含 surface 和 id。</returns>
    public static WorkshopCommand Unregister(string requestId, string surface, string id) =>
        WorkshopHost.Request(requestId, "pet_ui.unregister", new { surface, id });

    /// <summary>分页读取当前 Mod 的桌宠界面注册项。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <param name="offset">起始偏移，范围 0–16，默认 0；继续分页使用上次返回的 next_offset。</param>
    /// <returns>请求命令。成功数据包含 entries、total 和 next_offset，末页为 -1，每页最多八项。</returns>
    public static WorkshopCommand List(string requestId, int offset = 0) =>
        WorkshopHost.Request(requestId, "pet_ui.list", new { offset });

    /// <summary>读取正式玩家余额、豪格和在线奖励倒计时。</summary>
    /// <param name="requestId">请求关联 ID，在同一事件批次内唯一。</param>
    /// <returns>请求命令。成功数据包含 current_haoyi、dollars_tenths、rank、rank_title 和 reward_countdown，刀乐单位为十分之一。</returns>
    public static WorkshopCommand Snapshot(string requestId) =>
        WorkshopHost.Request(requestId, "pet_ui.snapshot");

    private static WorkshopCommand Register<T>(string requestId, string surface, string id, T spec) =>
        WorkshopHost.Request(requestId, "pet_ui.register", new { surface, id, spec });
}

/// <summary>作者自己的桌宠快捷按钮，点击向所属 Mod 发送 pet_ui_action。</summary>
/// <param name="Label">按钮标签，单行且最多 64 个字符。</param>
/// <param name="ActionId">点击动作 ID，省略时使用注册条目 ID。</param>
/// <param name="Tooltip">单行悬停提示，最多 160 个字符，省略时使用 Label。</param>
/// <param name="IconAsset">内嵌图片资源 ID，省略时使用宿主工坊图标。</param>
/// <param name="Enabled">按钮是否可点击，默认 true。</param>
public sealed record WorkshopPetButton(
    string Label,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? ActionId = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Tooltip = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? IconAsset = null,
    bool Enabled = true);

/// <summary>修改已有官方按钮的显示样式，保留其原有点击动作。</summary>
/// <param name="Target">官方按钮目标，支持 dialogue、rain、sandevistan、military_sandevistan、wulianghaozhu_domain、fumo_yuhaozi_domain。</param>
/// <param name="Tooltip">单行悬停提示，最多 160 个字符；与 IconAsset 至少设置一项。</param>
/// <param name="IconAsset">内嵌图片资源 ID；与 Tooltip 至少设置一项。</param>
public sealed record WorkshopPetButtonStyle(
    string Target,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Tooltip = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? IconAsset = null);

/// <summary>桌宠状态面板的一条附加只读状态行。</summary>
/// <param name="Label">单行状态标签，最多 64 个字符。</param>
/// <param name="Value">单行显示值，最多 64 个字符。</param>
/// <param name="IconAsset">可选内嵌图片资源 ID。</param>
/// <param name="Accent">可选强调色，格式为 #RRGGBB 或 #RRGGBBAA。</param>
public sealed record WorkshopPetStatusRow(
    string Label,
    string Value,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? IconAsset = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Accent = null);

/// <summary>桌宠悬停名牌内容，至少设置一项文字、图片或配色。</summary>
/// <param name="Subtitle">单行副标题，最多 64 个字符。</param>
/// <param name="Title">自定义称号，单行且最多 64 个字符，须同时指定 CharacterId。</param>
/// <param name="CharacterId">仅对同一 Mod 注册并启用的此桌宠显示；省略时应用共享名牌样式。</param>
/// <param name="LogoAsset">可选 Logo 内嵌图片资源 ID。</param>
/// <param name="BackgroundAsset">可选名牌底图内嵌图片资源 ID。</param>
/// <param name="Accent">可选强调色，格式为 #RRGGBB 或 #RRGGBBAA。</param>
public sealed record WorkshopPetNameplate(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Subtitle = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Title = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? CharacterId = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? LogoAsset = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? BackgroundAsset = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Accent = null);
