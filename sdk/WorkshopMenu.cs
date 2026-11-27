using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Jiahao.ModSdk;

/// <summary>在宿主开放的右键菜单挂载点注册菜单。</summary>
public static class WorkshopMenu
{
    public const string ApiVersion = "1.3.0";
    public const string ActionEvent = "menu_action";

    /// <summary>列出可供注册使用的稳定挂载点 ID。</summary>
    public static WorkshopCommand ListAnchors(string requestId) =>
        WorkshopHost.Request(requestId, "menu.anchors");

    /// <summary>用一次请求新增菜单树，或替换当前 Mod 下同 ID 的菜单树。</summary>
    public static WorkshopCommand Register(string requestId, string menuId, IReadOnlyList<WorkshopMenuItem> items, string target = "main") =>
        WorkshopHost.Request(requestId, "menu.register_tree", new { id = menuId, target, items });

    /// <summary>移除当前 Mod 的菜单树及其菜单项。</summary>
    public static WorkshopCommand Unregister(string requestId, string menuId) =>
        WorkshopHost.Request(requestId, "menu.unregister_tree", new { id = menuId });
}

/// <summary>菜单动作。提供子项时，此项作为子菜单。</summary>
public sealed record WorkshopMenuItem(
    string Id,
    string Label,
    bool Enabled = true,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<WorkshopMenuItem>? Children = null);
