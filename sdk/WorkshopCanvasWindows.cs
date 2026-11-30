using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;

namespace Jiahao.ModSdk;

/// <summary>从菜单等入口打开独立画布窗口，管理其画布、计时与生命周期。</summary>
public static class WorkshopCanvasWindows
{
    public const string OpenOperation = "canvas_window.open";

    /// <summary>打开并居中显示独立画布窗口，或聚焦当前 Mod 已打开的同 ID 窗口。</summary>
    public static WorkshopCommand Open(string requestId, string windowId, string title,
        WorkshopCanvasWindowSize preferredSize, WorkshopCanvasWindowSize minimumSize) =>
        WorkshopHost.Request(requestId, OpenOperation, new
        {
            id = windowId, title, preferred_size = preferredSize, minimum_size = minimumSize
        });

    /// <summary>向指定窗口会话和布局提交一批 WorkshopCanvas 绘制命令。坐标以实际内容区的逻辑单位计。</summary>
    public static WorkshopCommand Draw(string requestId, WorkshopCanvasWindowLayout layout,
        IReadOnlyList<WorkshopCommand> commands) =>
        WorkshopHost.Request(requestId, "canvas_window.draw", new
        {
            id = layout.Session.WindowId, session_id = layout.Session.SessionId,
            layout_revision = layout.Revision, commands
        });

    /// <summary>设置窗口计时频率，1–30 Hz。传入 0 停止计时。须声明 timers 能力。</summary>
    public static WorkshopCommand SetTicks(string requestId, WorkshopCanvasWindowSession session, int frequencyHz) =>
        WorkshopHost.Request(requestId, "canvas_window.set_ticks", new
        {
            id = session.WindowId, session_id = session.SessionId, frequency_hz = frequencyHz
        });

    /// <summary>关闭指定窗口会话。</summary>
    public static WorkshopCommand Close(string requestId, WorkshopCanvasWindowSession session) =>
        WorkshopHost.Request(requestId, "canvas_window.close", new { id = session.WindowId, session_id = session.SessionId });

    /// <summary>读取成功打开或聚焦窗口后的首个布局快照。</summary>
    public static bool TryReadOpened(WorkshopHostResult result, out WorkshopCanvasWindowLayout layout)
    {
        layout = default;
        var data = result.Data;
        if (!result.Ok || result.Operation != OpenOperation || data.ValueKind != JsonValueKind.Object
            || !TryReadString(data, "window_id", out var windowId) || !TryReadString(data, "session_id", out var sessionId)
            || !TryReadPositiveInt(data, "content_width", out var width)
            || !TryReadPositiveInt(data, "content_height", out var height)
            || !TryReadPositiveInt(data, "layout_revision", out var revision)) return false;

        layout = new(new(windowId, sessionId), new(width, height), revision);
        return true;
    }

    /// <summary>读取窗口尺寸或画布缩放发生变化后的布局快照。</summary>
    public static bool TryReadResized(WorkshopEvent @event, out WorkshopCanvasWindowLayout layout)
    {
        layout = default;
        if (@event.Name != WorkshopEvents.CanvasWindowResized || !TryReadSession(@event, out var session)
            || !TryReadPositiveInt(@event.Fields, "content_width", out var width)
            || !TryReadPositiveInt(@event.Fields, "content_height", out var height)
            || !TryReadPositiveInt(@event.Fields, "layout_revision", out var revision)) return false;

        layout = new(session, new(width, height), revision);
        return true;
    }

    /// <summary>读取独立画布窗口事件的归属。关闭后重开会得到新的会话 ID。</summary>
    public static bool TryReadSession(WorkshopEvent @event, out WorkshopCanvasWindowSession session)
    {
        session = default;
        if (@event.Name is not (WorkshopEvents.CanvasWindowResized or WorkshopEvents.CanvasWindowPointer
                or WorkshopEvents.CanvasWindowTick or WorkshopEvents.CanvasWindowClosed)
            || !@event.Fields.TryGetValue("window_id", out var windowId) || string.IsNullOrEmpty(windowId)
            || !@event.Fields.TryGetValue("session_id", out var sessionId) || string.IsNullOrEmpty(sessionId)) return false;

        session = new(windowId, sessionId);
        return true;
    }

    private static bool TryReadString(JsonElement data, string key, out string value)
    {
        value = "";
        if (!data.TryGetProperty(key, out var field) || field.ValueKind != JsonValueKind.String) return false;
        value = field.GetString() ?? "";
        return value.Length > 0;
    }

    private static bool TryReadPositiveInt(JsonElement data, string key, out int value)
    {
        value = 0;
        return data.TryGetProperty(key, out var field) && field.ValueKind == JsonValueKind.Number
            && field.TryGetInt32(out value) && value > 0;
    }

    private static bool TryReadPositiveInt(IReadOnlyDictionary<string, string> fields, string key, out int value)
    {
        value = 0;
        return fields.TryGetValue(key, out var field)
            && int.TryParse(field, NumberStyles.None, CultureInfo.InvariantCulture, out value) && value > 0;
    }
}

/// <summary>独立窗口画布在逻辑坐标系中的宽和高。</summary>
public readonly record struct WorkshopCanvasWindowSize(int Width, int Height);

/// <summary>一个独立画布窗口及其当前打开会话。会话 ID 由宿主签发。</summary>
public readonly record struct WorkshopCanvasWindowSession(string WindowId, string SessionId);

/// <summary>窗口会话当前的可绘制区域和布局版本。版本随画布尺寸或缩放变化递增。</summary>
public readonly record struct WorkshopCanvasWindowLayout(WorkshopCanvasWindowSession Session, WorkshopCanvasWindowSize ContentSize, int Revision);
