using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Jiahao.ModSdk;

/// <summary>管理当前 Mod 的角色资料。每类内容最多 24 条，单条记录最多 1024 个 UTF-8 字节。</summary>
public static class WorkshopCharacters
{
    /// <summary>注册或更新角色资料，供对白显示说话者名称及作者页面引用头像。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一，长度为 1–64。</param>
    /// <param name="id">当前 Mod 内的角色 ID。以字母或下划线开头，后续可包含字母、数字、下划线或短横线，最多 64 字符。</param>
    /// <param name="name">非空角色名称，最多 128 个 UTF-8 字节。</param>
    /// <param name="portraitAsset">供作者绘制时引用的头像资源 ID，默认空字符串。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 id、name 和 portrait_asset。</returns>
    public static WorkshopCommand Register(string requestId, string id, string name, string portraitAsset = "") =>
        WorkshopHost.Request(requestId, "character.register", new { id, name, portrait_asset = portraitAsset });

    /// <summary>按 ID 排序读取当前 Mod 的角色资料。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="offset">起始偏移量，范围 0–24，默认 0。</param>
    /// <param name="limit">本页最多读取的记录数，范围 1–8，默认 8。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 entries、total 和 next_offset；末页的 next_offset 为 -1。</returns>
    public static WorkshopCommand List(string requestId, int offset = 0, int limit = 8) =>
        WorkshopHost.Request(requestId, "character.list", new { offset, limit });
}

/// <summary>管理当前 Mod 的对白，并请求桌宠以气泡显示已注册的对白。</summary>
public static class WorkshopDialogue
{
    /// <summary>注册或更新一条持久保存的对白。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 内的对白 ID，最多 64 字符，使用稳定内容键格式。</param>
    /// <param name="text">非空对白文本，最多 512 个 UTF-8 字节。</param>
    /// <param name="characterId">当前 Mod 已注册的说话者角色 ID，默认空字符串。指定角色后，气泡会显示其名称。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 id、text 和 character_id。</returns>
    public static WorkshopCommand Register(string requestId, string id, string text, string characterId = "") =>
        WorkshopHost.Request(requestId, "dialogue.register", new { id, text, character_id = characterId });

    /// <summary>按 ID 排序读取当前 Mod 的对白。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="offset">起始偏移量，范围 0–24，默认 0。</param>
    /// <param name="limit">本页最多读取的记录数，范围 1–8，默认 8。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 entries、total 和 next_offset；末页的 next_offset 为 -1。</returns>
    public static WorkshopCommand List(string requestId, int offset = 0, int limit = 8) =>
        WorkshopHost.Request(requestId, "dialogue.list", new { offset, limit });

    /// <summary>请求桌宠显示已注册的对白气泡，成功时发送 dialogue_shown 事件。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 已注册的对白 ID。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 id；无法显示时返回 presentation_unavailable。</returns>
    public static WorkshopCommand Show(string requestId, string id) =>
        WorkshopHost.Request(requestId, "dialogue.show", new { id });
}

/// <summary>把当前 Mod 的动作 ID 关联到现有内容包中的表演。</summary>
public static class WorkshopActions
{
    /// <summary>注册或更新一项内容包表演引用。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 内的动作 ID，最多 64 字符，使用稳定内容键格式。</param>
    /// <param name="packId">现有内容包的 ID，非空，最多 128 个 UTF-8 字节。</param>
    /// <param name="actionId">内容包中的表演 ID，非空，最多 128 个 UTF-8 字节。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 id、pack_id 和 action_id。</returns>
    public static WorkshopCommand Register(string requestId, string id, string packId, string actionId) =>
        WorkshopHost.Request(requestId, "action.register", new { id, pack_id = packId, action_id = actionId });

    /// <summary>按 ID 排序读取当前 Mod 的表演引用。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="offset">起始偏移量，范围 0–24，默认 0。</param>
    /// <param name="limit">本页最多读取的记录数，范围 1–8，默认 8。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 entries、total 和 next_offset；末页的 next_offset 为 -1。</returns>
    public static WorkshopCommand List(string requestId, int offset = 0, int limit = 8) =>
        WorkshopHost.Request(requestId, "action.list", new { offset, limit });

    /// <summary>请求播放已注册的表演，成功时发送 action_played 事件。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 已注册的动作 ID，对应内容包须已启用且表演可用。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 id；表演不可用时返回 action_unavailable。</returns>
    public static WorkshopCommand Play(string requestId, string id) =>
        WorkshopHost.Request(requestId, "action.play", new { id });
}

/// <summary>管理当前 Mod 独立保存的任务及到期提醒。</summary>
public static class WorkshopTasks
{
    /// <summary>注册或更新任务。重新注册保留完成状态，截止时间相同时保留提醒状态。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 内的任务 ID，最多 64 字符，使用稳定内容键格式。</param>
    /// <param name="title">非空任务标题，最多 256 个 UTF-8 字节。</param>
    /// <param name="dueUnix">截止时间的 Unix 秒数，范围 0–4000000000，默认 0，表示没有定时提醒。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 id、title、due_unix、completed 和 reminded。</returns>
    public static WorkshopCommand Register(string requestId, string id, string title, long dueUnix = 0) =>
        WorkshopHost.Request(requestId, "task.register", new { id, title, due_unix = dueUnix });

    /// <summary>按 ID 排序读取当前 Mod 的任务及完成、提醒状态。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="offset">起始偏移量，范围 0–24，默认 0。</param>
    /// <param name="limit">本页最多读取的记录数，范围 1–8，默认 8。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 entries、total 和 next_offset；末页的 next_offset 为 -1。</returns>
    public static WorkshopCommand List(string requestId, int offset = 0, int limit = 8) =>
        WorkshopHost.Request(requestId, "task.list", new { offset, limit });

    /// <summary>完成已注册任务并停止其定时提醒。首次完成时发送 task_completed 事件。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 已注册的任务 ID；重复完成会返回现有完成记录。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含已完成任务的 id、title、due_unix、completed 和 reminded。</returns>
    public static WorkshopCommand Complete(string requestId, string id) =>
        WorkshopHost.Request(requestId, "task.complete", new { id });

    /// <summary>删除当前 Mod 已注册的任务及其提醒记录。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 已注册的任务 ID。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 id；记录不存在时返回 entry_not_found。</returns>
    public static WorkshopCommand Delete(string requestId, string id) =>
        WorkshopHost.Request(requestId, "task.delete", new { id });
}

/// <summary>检查当前 Mod 任务的到期提醒；宿主也会每秒自动检查活跃 Mod。</summary>
public static class WorkshopSchedule
{
    /// <summary>按当前系统 Unix 时间检查并发送到期任务提醒，同时保存已提醒状态。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 delivered；每项提醒通过 reminder_due 事件通知。</returns>
    public static WorkshopCommand Poll(string requestId) =>
        WorkshopHost.Request(requestId, "schedule.poll");
}

/// <summary>管理当前 Mod 独立保存的挑战目标和累计进度。</summary>
public static class WorkshopChallenges
{
    /// <summary>注册挑战或更新其标题。已有挑战的目标值固定，重新声明会保留进度。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 内的挑战 ID，最多 64 字符，使用稳定内容键格式。</param>
    /// <param name="title">非空挑战标题，最多 256 个 UTF-8 字节。</param>
    /// <param name="target">目标进度，范围 1–2000000000。已有挑战修改目标会返回 challenge_target_changed。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 id、title、target 和 progress。</returns>
    public static WorkshopCommand Register(string requestId, string id, string title, int target) =>
        WorkshopHost.Request(requestId, "challenge.register", new { id, title, target });

    /// <summary>按 ID 排序读取当前 Mod 的挑战及进度。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="offset">起始偏移量，范围 0–24，默认 0。</param>
    /// <param name="limit">本页最多读取的记录数，范围 1–8，默认 8。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 entries、total 和 next_offset；末页的 next_offset 为 -1。</returns>
    public static WorkshopCommand List(string requestId, int offset = 0, int limit = 8) =>
        WorkshopHost.Request(requestId, "challenge.list", new { offset, limit });

    /// <summary>增加挑战进度，最多达到目标值。进度变化时发送 challenge_progress，首次达到目标时发送 challenge_completed。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 已注册的挑战 ID。</param>
    /// <param name="amount">增加的进度，范围 1–2000000000，默认 1。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 id、title、target 和 progress。</returns>
    public static WorkshopCommand Advance(string requestId, string id, int amount = 1) =>
        WorkshopHost.Request(requestId, "challenge.advance", new { id, amount });
}

/// <summary>管理当前 Mod 运行期间的当前活动；进入其他活动时先发送离开事件，再发送进入事件。</summary>
public static class WorkshopActivity
{
    /// <summary>进入指定活动。同一活动 ID 再次进入时返回原有活动资料。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 内的活动 ID，最多 64 字符，使用稳定内容键格式。</param>
    /// <param name="title">活动标题，非空时最多 128 个 UTF-8 字节。省略时使用活动 ID；空字符串会被宿主拒绝。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 activity，其字段为 id 和 title。</returns>
    public static WorkshopCommand Enter(string requestId, string id, string? title = null) =>
        WorkshopHost.Request(requestId, "activity.enter", new ActivityArguments(id, title));

    /// <summary>离开当前活动，有活动时发送 activity_left 事件。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含空的 activity 对象。</returns>
    public static WorkshopCommand Leave(string requestId) =>
        WorkshopHost.Request(requestId, "activity.leave");

    /// <summary>读取当前活动，不修改活动状态。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 activity；尚未进入活动时为空对象。</returns>
    public static WorkshopCommand Snapshot(string requestId) =>
        WorkshopHost.Request(requestId, "activity.snapshot");

    private sealed record ActivityArguments(
        string Id,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Title);
}

/// <summary>注册和解析当前 Mod 的多语言文本。</summary>
public static class WorkshopLocale
{
    /// <summary>注册或更新一组翻译，解析时优先精确匹配语言键，再使用回退语言。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 内的翻译记录 ID，最多 64 字符，使用稳定内容键格式。</param>
    /// <param name="translations">1–8 个语言键与非空文本的映射。语言键为 1–16 个字母、下划线或短横线，文本最多 256 个 UTF-8 字节。</param>
    /// <param name="fallback">映射中存在的回退语言键，默认 en。所有记录字段合计最多 1024 个 UTF-8 字节。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 id、translations 和 fallback。</returns>
    public static WorkshopCommand Register(string requestId, string id, IReadOnlyDictionary<string, string> translations, string fallback = "en") =>
        WorkshopHost.Request(requestId, "locale.register", new { id, translations, fallback });

    /// <summary>解析已注册文本。请求语言缺少翻译时返回该记录的回退文本。</summary>
    /// <param name="requestId">本次请求的关联 ID，须在同一事件批次内唯一。</param>
    /// <param name="id">当前 Mod 已注册的翻译记录 ID。</param>
    /// <param name="language">请求的语言键，省略时使用宿主当前语言。语言键为 1–16 个字母、下划线或短横线。</param>
    /// <returns>待宿主执行的命令。host_result 成功数据包含 id、language 和 text，language 保留所请求的语言键。</returns>
    public static WorkshopCommand Resolve(string requestId, string id, string? language = null) =>
        WorkshopHost.Request(requestId, "locale.resolve", new ResolveArguments(id, language));

    private sealed record ResolveArguments(
        string Id,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Language);
}
