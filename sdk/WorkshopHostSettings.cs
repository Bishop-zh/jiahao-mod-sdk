using System.Collections.Generic;

namespace Jiahao.ModSdk;

/// <summary>发现宿主开放的成组设置，读取当前值并申请会话级覆盖。</summary>
public static class WorkshopHostSettings
{
    /// <summary>分页查询开放的配置组及其可读写字段。</summary>
    public static WorkshopCommand ListGroups(string requestId, int offset = 0) =>
        WorkshopHost.Request(requestId, "host_settings.list_groups", new { offset });

    /// <summary>分页查询组内某个枚举字段可选的值。</summary>
    public static WorkshopCommand ListOptions(string requestId, string group, string field, int offset = 0) =>
        WorkshopHost.Request(requestId, "host_settings.list_options", new { group, field, offset });

    /// <summary>读取配置组的当前生效值、状态和覆盖归属。</summary>
    public static WorkshopCommand GetGroup(string requestId, string group) =>
        WorkshopHost.Request(requestId, "host_settings.get_group", new { group });

    /// <summary>一次校验并覆盖同一组中的多个字段。未指定的字段使用当前生效值。</summary>
    public static WorkshopCommand ApplyOverride(string requestId, string group, IReadOnlyDictionary<string, object> values) =>
        WorkshopHost.Request(requestId, "host_settings.apply_override", new { group, values });

    /// <summary>释放当前 Mod 对该组的覆盖，重新应用玩家的宿主设置。</summary>
    public static WorkshopCommand ClearOverride(string requestId, string group) =>
        WorkshopHost.Request(requestId, "host_settings.clear_override", new { group });
}
