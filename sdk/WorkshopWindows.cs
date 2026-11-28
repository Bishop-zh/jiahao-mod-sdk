using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Jiahao.ModSdk;

/// <summary>创建和管理当前 Mod 拥有的独立桌面窗口。需要声明 host 能力。</summary>
public static class WorkshopWindows
{
    /// <summary>玩家点击窗口动作按钮时的事件名，字段包含 window_id 和 action_id。</summary>
    public const string ActionEvent = "window_action";
    /// <summary>窗口关闭时的事件名，字段包含 window_id 和 reason。</summary>
    public const string ClosedEvent = "window_closed";

    /// <summary>创建窗口，或更新并显示同 ID 窗口。每个 Mod 最多同时拥有四个窗口。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="windowId">当前 Mod 内的窗口 ID，长度为 1–64，使用小写字母、数字、下划线、短横线、点或冒号。</param>
    /// <param name="title">窗口标题，最多 128 个 UTF-8 字节，默认为 Mod。</param>
    /// <param name="text">窗口正文，最多 4096 个 UTF-8 字节，默认为空。</param>
    /// <param name="actions">最多八个动作按钮，动作 ID 在窗口内须唯一。null 表示没有动作。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 id、title、visible、x、y、width 和 height。</returns>
    public static WorkshopCommand Open(string requestId, string windowId, string title = "Mod", string text = "", IReadOnlyList<WorkshopWindowAction>? actions = null) =>
        WorkshopHost.Request(requestId, "window.open", new { id = windowId, title, text, actions = actions ?? Array.Empty<WorkshopWindowAction>() });

    /// <summary>更新已有窗口的指定展示字段。传入空动作列表可清除全部动作按钮。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="windowId">要更新的窗口 ID。</param>
    /// <param name="title">新标题，最多 128 个 UTF-8 字节。null 保留现有标题。</param>
    /// <param name="text">新正文，最多 4096 个 UTF-8 字节。null 保留现有正文。</param>
    /// <param name="actions">新动作列表，最多八项。null 保留现有动作。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含更新后的窗口几何与展示快照。</returns>
    public static WorkshopCommand Update(string requestId, string windowId, string? title = null, string? text = null, IReadOnlyList<WorkshopWindowAction>? actions = null) =>
        WorkshopHost.Request(requestId, "window.update", new WindowUpdate(windowId, title, text, actions));

    /// <summary>关闭并移除当前 Mod 的窗口，同时产生 reason 为 requested 的 window_closed 事件。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="windowId">要关闭的窗口 ID。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 id。</returns>
    public static WorkshopCommand Close(string requestId, string windowId) =>
        WorkshopHost.Request(requestId, "window.close", new { id = windowId });

    /// <summary>按 ID 排序列出当前 Mod 的窗口快照。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <returns>请求命令。成功的 host_result.Data.windows 包含各窗口的 id、title、visible 和桌面几何。</returns>
    public static WorkshopCommand List(string requestId) => WorkshopHost.Request(requestId, "window.list");

    /// <summary>读取当前 Mod 窗口在桌面中的实际位置与尺寸，单位为桌面像素。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="windowId">要查询的窗口 ID。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 id、title、visible、x、y、width 和 height。</returns>
    public static WorkshopCommand GetGeometry(string requestId, string windowId) =>
        WorkshopHost.Request(requestId, "desktop.geometry", new { id = windowId });

    /// <summary>移动或调整窗口大小。宿主按可用显示区域和缩放后的最小尺寸约束实际结果。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="windowId">要调整的窗口 ID。</param>
    /// <param name="x">桌面横坐标，绝对值最多 100000。null 保留现值。</param>
    /// <param name="y">桌面纵坐标，绝对值最多 100000。null 保留现值。</param>
    /// <param name="width">窗口宽度，单位为桌面像素，取值 1–100000。null 保留现值。</param>
    /// <param name="height">窗口高度，单位为桌面像素，取值 1–100000。null 保留现值。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含受约束后的窗口快照，几何字段为实际值。</returns>
    public static WorkshopCommand SetGeometry(string requestId, string windowId, int? x = null, int? y = null, int? width = null, int? height = null) =>
        WorkshopHost.Request(requestId, "desktop.set_geometry", new GeometryUpdate(windowId, x, y, width, height));

    private sealed record WindowUpdate(
        string Id,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Title,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Text,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<WorkshopWindowAction>? Actions);

    private sealed record GeometryUpdate(
        string Id,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? X,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? Y,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? Width,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? Height);
}

/// <summary>独立 Mod 窗口中的动作按钮。</summary>
/// <param name="Id">窗口内唯一的动作 ID，点击后通过 window_action 的 action_id 返回。</param>
/// <param name="Label">按钮文字，最多 128 个 UTF-8 字节。</param>
public sealed record WorkshopWindowAction(string Id, string Label);
