using System.Text.Json.Serialization;

namespace Jiahao.ModSdk;

/// <summary>为宿主桌宠添加控件或自定义外观。</summary>
public static class WorkshopPetUi
{
    public const string ApiVersion = "1.3.0";
    public const string ActionEvent = "pet_ui_action";
    public const string QuickButton = "quick_button";
    public const string StatusRow = "status_row";
    public const string Nameplate = "nameplate";

    public static WorkshopCommand Register(string requestId, string id, WorkshopPetButton spec) =>
        Register(requestId, QuickButton, id, spec);

    public static WorkshopCommand Register(string requestId, string id, WorkshopPetButtonStyle spec) =>
        Register(requestId, QuickButton, id, spec);

    public static WorkshopCommand Register(string requestId, string id, WorkshopPetStatusRow spec) =>
        Register(requestId, StatusRow, id, spec);

    public static WorkshopCommand Register(string requestId, string id, WorkshopPetNameplate spec) =>
        Register(requestId, Nameplate, id, spec);

    public static WorkshopCommand Unregister(string requestId, string surface, string id) =>
        WorkshopHost.Request(requestId, "pet_ui.unregister", new { surface, id });

    public static WorkshopCommand List(string requestId, int offset = 0) =>
        WorkshopHost.Request(requestId, "pet_ui.list", new { offset });

    /// <summary>读取正式余额、豪格与在线奖励倒计时。</summary>
    public static WorkshopCommand Snapshot(string requestId) =>
        WorkshopHost.Request(requestId, "pet_ui.snapshot");

    private static WorkshopCommand Register<T>(string requestId, string surface, string id, T spec) =>
        WorkshopHost.Request(requestId, "pet_ui.register", new { surface, id, spec });
}

public sealed record WorkshopPetButton(
    string Label,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? ActionId = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Tooltip = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? IconAsset = null,
    bool Enabled = true);

/// <summary>修改已有官方按钮的显示样式。</summary>
public sealed record WorkshopPetButtonStyle(
    string Target,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Tooltip = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? IconAsset = null);

public sealed record WorkshopPetStatusRow(
    string Label,
    string Value,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? IconAsset = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Accent = null);

public sealed record WorkshopPetNameplate(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Subtitle = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Title = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? CharacterId = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? LogoAsset = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? BackgroundAsset = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Accent = null);
