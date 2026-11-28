using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Jiahao.ModSdk;

/// <summary>在官方背包、商店、设置或工坊窗口内添加当前 Mod 的扩展页。</summary>
public static class WorkshopWindowExtensions
{
    /// <summary>玩家点击扩展页按钮时的事件名，字段包含 feature_id、extension_id 和 action_id。</summary>
    public const string ActionEvent = "window_extension_action";
    /// <summary>玩家提交输入框时的事件名，字段包含 feature_id、extension_id、input_id 和 text。</summary>
    public const string SubmitEvent = "window_extension_submit";

    /// <summary>新增一个官方窗口扩展页，每个 Mod 最多八页。重复 ID 返回 extension_exists。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="extensionId">当前 Mod 内唯一的扩展页 ID。</param>
    /// <param name="target">承载扩展页的官方功能窗口。</param>
    /// <param name="title">扩展页标题，必填，最多 96 个字符。</param>
    /// <param name="text">正文，最多 1024 个字符，默认为空。</param>
    /// <param name="actions">最多六个动作按钮，null 表示没有动作。</param>
    /// <param name="inputs">最多四个文本输入框，null 表示没有输入框。输入框与按钮的 ID 须互相唯一。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 id 和 feature_id。</returns>
    public static WorkshopCommand Register(string requestId, string extensionId, WorkshopWindowTarget target, string title, string text = "", IReadOnlyList<WorkshopExtensionAction>? actions = null, IReadOnlyList<WorkshopExtensionInput>? inputs = null) =>
        WorkshopHost.Request(requestId, "window_extension.register", new
        {
            id = extensionId,
            feature_id = TargetId(target),
            title,
            text,
            actions = actions ?? Array.Empty<WorkshopExtensionAction>(),
            inputs = inputs ?? Array.Empty<WorkshopExtensionInput>()
        });

    /// <summary>更新已有扩展页的指定字段。空动作或输入列表可清除对应控件。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="extensionId">要更新的扩展页 ID。</param>
    /// <param name="target">新的承载窗口。null 保留现有承载窗口。</param>
    /// <param name="title">新标题，最多 96 个字符。null 保留现值。</param>
    /// <param name="text">新正文，最多 1024 个字符。null 保留现值。</param>
    /// <param name="actions">新按钮列表，最多六项。null 保留现有按钮。</param>
    /// <param name="inputs">新输入框列表，最多四项。null 保留现有输入框。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 id 和更新后的 feature_id。</returns>
    public static WorkshopCommand Update(string requestId, string extensionId, WorkshopWindowTarget? target = null, string? title = null, string? text = null, IReadOnlyList<WorkshopExtensionAction>? actions = null, IReadOnlyList<WorkshopExtensionInput>? inputs = null) =>
        WorkshopHost.Request(requestId, "window_extension.update", new ExtensionUpdate(extensionId, target.HasValue ? TargetId(target.Value) : null, title, text, actions, inputs));

    /// <summary>移除当前 Mod 的扩展页，正在显示时恢复官方内容。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="extensionId">要移除的扩展页 ID。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 id。</returns>
    public static WorkshopCommand Remove(string requestId, string extensionId) =>
        WorkshopHost.Request(requestId, "window_extension.remove", new { id = extensionId });

    /// <summary>列出当前 Mod 已注册的官方窗口扩展页。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <returns>请求命令。成功的 host_result.Data.extensions 包含 id、feature_id 和 title。</returns>
    public static WorkshopCommand List(string requestId) => WorkshopHost.Request(requestId, "window_extension.list");

    /// <summary>打开承载窗口并显示指定扩展页，宿主不可打开窗口时返回 window_unavailable。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="extensionId">要打开的扩展页 ID。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 id 和 feature_id。</returns>
    public static WorkshopCommand Open(string requestId, string extensionId) =>
        WorkshopHost.Request(requestId, "window_extension.open", new { id = extensionId });

    /// <summary>退出扩展页并显示原官方页面，承载窗口保持打开。</summary>
    /// <param name="requestId">本次请求的关联 ID，同一事件批次中须唯一。</param>
    /// <param name="extensionId">要退出的扩展页 ID。</param>
    /// <returns>请求命令。成功的 host_result.Data 包含 id。</returns>
    public static WorkshopCommand Close(string requestId, string extensionId) =>
        WorkshopHost.Request(requestId, "window_extension.close", new { id = extensionId });

    private static string TargetId(WorkshopWindowTarget target) => target switch
    {
        WorkshopWindowTarget.Inventory => "inventory",
        WorkshopWindowTarget.Shop => "shop",
        WorkshopWindowTarget.Settings => "settings",
        WorkshopWindowTarget.Workshop => "workshop",
        _ => throw new ArgumentOutOfRangeException(nameof(target))
    };

    private sealed record ExtensionUpdate(
        string Id,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? FeatureId,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Title,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Text,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<WorkshopExtensionAction>? Actions,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<WorkshopExtensionInput>? Inputs);
}

/// <summary>允许添加 Mod 扩展页的官方功能窗口。</summary>
public enum WorkshopWindowTarget
{
    /// <summary>背包。</summary>
    Inventory,
    /// <summary>商店。</summary>
    Shop,
    /// <summary>设置。</summary>
    Settings,
    /// <summary>创意工坊管理器。</summary>
    Workshop
}

/// <summary>官方窗口扩展页中的动作按钮。</summary>
/// <param name="Id">页内唯一的控件 ID，点击后通过 window_extension_action 的 action_id 返回。</param>
/// <param name="Label">按钮文字，必填，最多 96 个字符。</param>
public sealed record WorkshopExtensionAction(string Id, string Label);

/// <summary>官方窗口扩展页中的文本输入框，提交时产生 window_extension_submit。</summary>
/// <param name="Id">页内唯一的控件 ID，提交时作为 input_id 返回。</param>
/// <param name="Label">输入框标签，必填，最多 96 个字符。</param>
/// <param name="Placeholder">空输入时的提示，最多 128 个字符。玩家输入最多 256 个字符和 1024 个 UTF-8 字节。</param>
public sealed record WorkshopExtensionInput(string Id, string Label, string Placeholder = "");
