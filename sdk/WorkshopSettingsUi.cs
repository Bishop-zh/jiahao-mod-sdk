using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Jiahao.ModSdk;

/// <summary>Contributes settings and authored pages to the built-in Settings window.</summary>
public static class WorkshopSettingsUi
{
    public const string ApiVersion = "1.3.0";
    public const string Settings = "settings";
    public const string Design = "design";
    public const string Page = "page";
    public const string Section = "section";
    public const string Replace = "replace";
    public const string ActionEvent = "settings_ui_action";
    public const string SubmitEvent = "settings_ui_submit";
    public const string InputEvent = "settings_ui_input";
    public const string ChangedEvent = "settings_ui_changed";
    public const string ErrorEvent = "settings_ui_error";

    public static WorkshopCommand Targets(string requestId, string surface = Settings, string? page = null, int offset = 0) =>
        WorkshopHost.Request(requestId, "settings_ui.targets", new TargetQuery(surface, page, offset));

    public static WorkshopCommand RegisterPage<T>(
        string requestId, string id, string title, T tree, string surface = Settings,
        string placement = Page, string target = "", IReadOnlyList<string>? settingIds = null,
        IReadOnlyList<string>? hostSettingIds = null) =>
        WorkshopHost.Request(requestId, "settings_ui.register_page",
            new PageDefinition<T>(id, title, tree, surface, placement, target, settingIds, hostSettingIds));

    public static WorkshopCommand RegisterForm(
        string requestId, string id, string title, IReadOnlyList<string>? settingIds = null,
        IReadOnlyList<string>? hostSettingIds = null, string surface = Settings,
        string placement = Page, string target = "") =>
        RegisterPage<object?>(requestId, id, title, null, surface, placement, target, settingIds, hostSettingIds);

    public static WorkshopCommand UpdateControl<T>(string requestId, string id, string controlId, T changes) =>
        WorkshopHost.Request(requestId, "settings_ui.update_control", new { id, control_id = controlId, changes });

    public static WorkshopCommand Override(string requestId, string id, string target, WorkshopSettingsControlOverride spec, string surface = Settings) =>
        WorkshopHost.Request(requestId, "settings_ui.register_override", new { id, surface, target, spec });

    public static WorkshopCommand Open(string requestId, string id) =>
        WorkshopHost.Request(requestId, "settings_ui.open", new { id });

    public static WorkshopCommand GetOfficialSetting(string requestId, string id, string surface = Settings) =>
        WorkshopHost.Request(requestId, "settings_ui.host_get", new { id, surface });

    public static WorkshopCommand SetOfficialSetting<T>(string requestId, string id, T value, string surface = Settings) =>
        WorkshopHost.Request(requestId, "settings_ui.host_set", new { id, surface, value });

    public static WorkshopCommand Remove(string requestId, string id) =>
        WorkshopHost.Request(requestId, "settings_ui.unregister", new { id });

    public static WorkshopCommand List(string requestId, int offset = 0) =>
        WorkshopHost.Request(requestId, "settings_ui.list", new { offset });

    public static WorkshopCommand RegisterSetting(string requestId, string id, string label, bool value) =>
        RegisterSetting(requestId, id, label, "bool", value);

    public static WorkshopCommand RegisterSetting(string requestId, string id, string label, int value) =>
        RegisterSetting(requestId, id, label, "int", value);

    public static WorkshopCommand RegisterSetting(string requestId, string id, string label, string value) =>
        RegisterSetting(requestId, id, label, "text", value);

    private static WorkshopCommand RegisterSetting<T>(string requestId, string id, string label, string type, T value) =>
        WorkshopHost.Request(requestId, "settings.register", new { id, label, type, @default = value });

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

public sealed record WorkshopSettingsControlOverride(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Text = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Tooltip = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? IconAsset = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? Visible = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? Enabled = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? ActionId = null);
