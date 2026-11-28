namespace Jiahao.ModSdk;

/// <summary>声明和持久保存当前 Mod 自己的布尔、整数或文本设置。需要 host 能力。</summary>
public static class WorkshopSettings
{
    /// <summary>注册当前 Mod 的布尔设置；已有保存值会保留，首次读取使用默认值。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">设置 ID，使用字母或下划线开头的字母、数字、下划线或短横线。</param>
    /// <param name="label">显示名称，非空且最多 96 个字符。</param>
    /// <param name="defaultValue">默认值，true 或 false。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、label、type、default 和 value。</returns>
    public static WorkshopCommand Register(string requestId, string id, string label, bool defaultValue) =>
        WorkshopHost.Request(requestId, "settings.register", new { id, label, type = "bool", @default = defaultValue });

    /// <summary>注册当前 Mod 的整数设置；已有保存值会保留，首次读取使用默认值。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">设置 ID，使用字母或下划线开头的字母、数字、下划线或短横线。</param>
    /// <param name="label">显示名称，非空且最多 96 个字符。</param>
    /// <param name="defaultValue">默认值，-2147483647 至 2147483647。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、label、type、default 和 value。</returns>
    public static WorkshopCommand Register(string requestId, string id, string label, int defaultValue) =>
        WorkshopHost.Request(requestId, "settings.register", new { id, label, type = "int", @default = defaultValue });

    /// <summary>注册当前 Mod 的文本设置；已有保存值会保留，首次读取使用默认值。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">设置 ID，使用字母或下划线开头的字母、数字、下划线或短横线。</param>
    /// <param name="label">显示名称，非空且最多 96 个字符。</param>
    /// <param name="defaultValue">默认值，JSON 编码最多 256 个 UTF-8 字节。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、label、type、default 和 value。</returns>
    public static WorkshopCommand Register(string requestId, string id, string label, string defaultValue) =>
        WorkshopHost.Request(requestId, "settings.register", new { id, label, type = "text", @default = defaultValue });

    /// <summary>分页列出当前 Mod 已注册的设置及保存值。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="offset">从零开始的偏移，范围 0–16，默认为零；每页最多八项。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 settings、total、next_offset，末页偏移为 -1。</returns>
    public static WorkshopCommand List(string requestId, int offset = 0) =>
        WorkshopHost.Request(requestId, "settings.list", new { offset });

    /// <summary>读取当前 Mod 某个已注册设置的当前值和默认值。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">通过 Register 注册的设置 ID。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、label、type、default 和 value。</returns>
    public static WorkshopCommand Get(string requestId, string id) =>
        WorkshopHost.Request(requestId, "settings.get", new { id });

    /// <summary>保存当前 Mod 已注册的布尔设置，刷新引用此设置的表单。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">已注册且类型与 value 相符的设置 ID。</param>
    /// <param name="value">要保存的值，true 或 false。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、label、type、default 和保存后的 value。</returns>
    public static WorkshopCommand Set(string requestId, string id, bool value) =>
        WorkshopHost.Request(requestId, "settings.set", new { id, value });

    /// <summary>保存当前 Mod 已注册的整数设置，刷新引用此设置的表单。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">已注册且类型与 value 相符的设置 ID。</param>
    /// <param name="value">要保存的值，-2147483647 至 2147483647。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、label、type、default 和保存后的 value。</returns>
    public static WorkshopCommand Set(string requestId, string id, int value) =>
        WorkshopHost.Request(requestId, "settings.set", new { id, value });

    /// <summary>保存当前 Mod 已注册的文本设置，刷新引用此设置的表单。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">已注册且类型与 value 相符的设置 ID。</param>
    /// <param name="value">要保存的值，JSON 编码最多 256 个 UTF-8 字节。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、label、type、default 和保存后的 value。</returns>
    public static WorkshopCommand Set(string requestId, string id, string value) =>
        WorkshopHost.Request(requestId, "settings.set", new { id, value });

    /// <summary>删除当前 Mod 某项设置的保存值，使其恢复注册的默认值。</summary>
    /// <param name="requestId">本次调用的关联 ID；同一事件批次内须唯一。</param>
    /// <param name="id">已通过 Register 注册的设置 ID。</param>
    /// <returns>应从 OnEvent 返回的命令；host_result 成功数据包含 id、label、type、default 和恢复后的 value。</returns>
    public static WorkshopCommand Reset(string requestId, string id) =>
        WorkshopHost.Request(requestId, "settings.reset", new { id });
}
