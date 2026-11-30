using System.Collections.Generic;

namespace Jiahao.ModSdk;

/// <summary>查询宿主提供的只读特效模板，管理当前 Mod 拥有的效果实例。</summary>
public static class WorkshopVisualEffects
{
    /// <summary>查询模板 ID、允许的渲染层、参数类型、默认值和范围，每页最多八项。</summary>
    public static WorkshopCommand ListTemplates(string requestId, int offset = 0) =>
        WorkshopHost.Request(requestId, "visual_effect.list_templates", new { offset });

    /// <summary>分页查询当前 Mod 的效果实例及其实际参数和开关。</summary>
    public static WorkshopCommand ListInstances(string requestId, int offset = 0) =>
        WorkshopHost.Request(requestId, "visual_effect.list_instances", new { offset });

    /// <summary>按模板和目标层创建一个默认关闭的实例。省略的参数使用模板默认值。</summary>
    public static WorkshopCommand Create(string requestId, string id, string template, string target,
        IReadOnlyDictionary<string, object>? parameters = null) =>
        WorkshopHost.Request(requestId, "visual_effect.create", new
        {
            id, template, target, parameters = parameters ?? new Dictionary<string, object>()
        });

    /// <summary>设置当前 Mod 的实例开关，从宿主回执读取实际启用状态。</summary>
    public static WorkshopCommand SetEnabled(string requestId, string id, bool enabled) =>
        WorkshopHost.Request(requestId, "visual_effect.set_enabled", new { id, enabled });

    /// <summary>同时更新当前 Mod 实例的多个参数。保留其余参数及开关状态。</summary>
    public static WorkshopCommand UpdateParameters(string requestId, string id, IReadOnlyDictionary<string, object> parameters) =>
        WorkshopHost.Request(requestId, "visual_effect.update_parameters", new { id, parameters });

    /// <summary>移除当前 Mod 拥有的实例。</summary>
    public static WorkshopCommand Remove(string requestId, string id) =>
        WorkshopHost.Request(requestId, "visual_effect.remove", new { id });
}
