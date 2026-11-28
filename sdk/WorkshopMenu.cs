using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Jiahao.ModSdk;

/// <summary>在宿主开放的右键菜单挂载点注册菜单。</summary>
public static class WorkshopMenu
{
    public const string ApiVersion = "1.3.0";
    public const string ActionEvent = "menu_action";

    /// <summary>列出可供注册使用的稳定挂载点 ID。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 anchors 数组。</returns>
    public static WorkshopCommand ListAnchors(string requestId) =>
        WorkshopHost.Request(requestId, "menu.anchors");

    /// <summary>用一次请求新增菜单树，或替换当前 Mod 下同 ID 的菜单树。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="menuId">当前 Mod 内的菜单树 ID。</param>
    /// <param name="items">菜单节点。整棵树最多 64 个节点、四层，节点 ID 须唯一。</param>
    /// <param name="target">挂载点 ID，默认为 main。可调用 ListAnchors 查询。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 id。</returns>
    public static WorkshopCommand Register(string requestId, string menuId, IReadOnlyList<WorkshopMenuItem> items, string target = "main") =>
        WorkshopHost.Request(requestId, "menu.register_tree", new { id = menuId, target, items });

    /// <summary>移除当前 Mod 的菜单树及其菜单项。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="menuId">要移除的菜单树 ID。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 id。</returns>
    public static WorkshopCommand Unregister(string requestId, string menuId) =>
        WorkshopHost.Request(requestId, "menu.unregister_tree", new { id = menuId });

    /// <summary>在指定右键菜单分区注册多级菜单树，同 ID 注册会整体替换旧树。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="menuId">当前 Mod 内的菜单树 ID。</param>
    /// <param name="items">菜单节点。整棵树最多 64 个节点、四层，节点 ID 须唯一。</param>
    /// <param name="target">菜单分区，默认在桌宠右键菜单首页。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 id。点击叶子项产生 menu_action。</returns>
    public static WorkshopCommand RegisterTree(string requestId, string menuId, IReadOnlyList<WorkshopMenuItem> items, WorkshopMenuTarget target = WorkshopMenuTarget.Main) =>
        Register(requestId, menuId, items, TargetId(target));

    /// <summary>移除当前 Mod 的整棵菜单树。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="menuId">要移除的菜单树 ID。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 id。</returns>
    public static WorkshopCommand UnregisterTree(string requestId, string menuId) => Unregister(requestId, menuId);

    /// <summary>注册或更新一个独立菜单动作，每个 Mod 最多 16 项。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="actionId">当前 Mod 内的动作 ID，点击后作为 menu_action 的 action_id 返回。</param>
    /// <param name="label">显示文字，最多 128 个 UTF-8 字节。</param>
    /// <param name="enabled">动作是否可点击，默认为 true。</param>
    /// <param name="target">动作挂载位置，默认放在该 Mod 自己的弹出菜单。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 id。</returns>
    public static WorkshopCommand RegisterAction(string requestId, string actionId, string label, bool enabled = true, WorkshopMenuActionTarget target = WorkshopMenuActionTarget.Private) =>
        WorkshopHost.Request(requestId, "menu.register", new { id = actionId, label, enabled, target = ActionTargetId(target) });

    /// <summary>移除当前 Mod 的独立菜单动作。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="actionId">要移除的独立动作 ID。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 id。</returns>
    public static WorkshopCommand UnregisterAction(string requestId, string actionId) =>
        WorkshopHost.Request(requestId, "menu.unregister", new { id = actionId });

    /// <summary>按动作 ID 排序列出当前 Mod 的独立菜单动作。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <returns>请求命令。成功的 host_result.Data.actions 包含 id、label、enabled 和 target。</returns>
    public static WorkshopCommand ListActions(string requestId) => WorkshopHost.Request(requestId, "menu.list");

    /// <summary>打开当前 Mod 的动作弹出菜单，菜单为空时返回 menu_empty。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 actions。点击动作产生 menu_action。</returns>
    public static WorkshopCommand OpenActions(string requestId) => WorkshopHost.Request(requestId, "menu.open");

    private static string TargetId(WorkshopMenuTarget target) => target switch
    {
        WorkshopMenuTarget.Main => "main",
        WorkshopMenuTarget.Play => "play",
        WorkshopMenuTarget.Hoho => "hoho",
        WorkshopMenuTarget.Time => "time",
        WorkshopMenuTarget.Notes => "notes",
        WorkshopMenuTarget.Life => "life",
        WorkshopMenuTarget.Money => "money",
        WorkshopMenuTarget.Sound => "sound",
        _ => throw new System.ArgumentOutOfRangeException(nameof(target))
    };

    private static string ActionTargetId(WorkshopMenuActionTarget target) => target switch
    {
        WorkshopMenuActionTarget.Private => "private",
        WorkshopMenuActionTarget.Main => "main",
        WorkshopMenuActionTarget.Play => "play",
        _ => throw new System.ArgumentOutOfRangeException(nameof(target))
    };
}

/// <summary>菜单动作。提供子项时，此项作为子菜单。</summary>
/// <param name="Id">整棵树内唯一的节点 ID。叶子项点击后作为 action_id 返回。</param>
/// <param name="Label">显示文字，最多 128 个 UTF-8 字节。</param>
/// <param name="Enabled">是否可点击。父节点禁用时其子项也禁用。</param>
/// <param name="Children">子菜单节点。null 表示动作项，子菜单须至少包含一项。</param>
public sealed record WorkshopMenuItem(
    string Id,
    string Label,
    bool Enabled = true,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<WorkshopMenuItem>? Children = null);

/// <summary>多级菜单可挂载的桌宠右键菜单分区。</summary>
public enum WorkshopMenuTarget
{
    /// <summary>右键菜单首页。</summary>
    Main,
    /// <summary>玩法。</summary>
    Play,
    /// <summary>HOHO 棋牌。</summary>
    Hoho,
    /// <summary>时间管理。</summary>
    Time,
    /// <summary>便签与记录。</summary>
    Notes,
    /// <summary>生活。</summary>
    Life,
    /// <summary>金钱。</summary>
    Money,
    /// <summary>声音。</summary>
    Sound
}

/// <summary>独立菜单动作可挂载的位置。</summary>
public enum WorkshopMenuActionTarget
{
    /// <summary>当前 Mod 的独立弹出菜单及其窗口菜单。</summary>
    Private,
    /// <summary>桌宠右键菜单首页。</summary>
    Main,
    /// <summary>桌宠右键菜单的玩法页。</summary>
    Play
}
