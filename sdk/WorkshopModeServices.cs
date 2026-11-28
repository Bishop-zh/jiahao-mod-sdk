using System.Globalization;

namespace Jiahao.ModSdk;

/// <summary>创建玩法计时命令。须声明 timers 能力，并订阅对应 timer 或 tick 事件。</summary>
public static class WorkshopTimers
{
    /// <summary>设置或重置一个一次性计时器。当前会话最多八个计时器。</summary>
    /// <param name="timerId">计时器稳定 ID。到期事件字段 timer_id 使用此 ID。</param>
    /// <param name="seconds">等待秒数，范围 0.05–3600，须为有限数。</param>
    /// <returns>timer_set 命令。到期触发 timer 后自动移除。</returns>
    public static WorkshopCommand Start(string timerId, double seconds) =>
        new("timer_set", timerId, seconds.ToString("R", CultureInfo.InvariantCulture));

    /// <summary>取消指定的一次性计时器。</summary>
    /// <param name="timerId">此前创建的计时器 ID。</param>
    /// <returns>timer_cancel 命令。</returns>
    public static WorkshopCommand Cancel(string timerId) => new("timer_cancel", timerId);

    /// <summary>开启当前玩法的周期 tick 事件。</summary>
    /// <param name="frequencyHz">每秒目标次数，范围 1–15。宿主按真实帧推进，事件带 delta 和 elapsed 秒数。</param>
    /// <returns>tick_start 命令。</returns>
    public static WorkshopCommand StartTicks(int frequencyHz) => new("tick_start", Value: frequencyHz.ToString(CultureInfo.InvariantCulture));

    /// <summary>停止周期 tick 事件。</summary>
    /// <returns>tick_stop 命令。</returns>
    public static WorkshopCommand StopTicks() => new("tick_stop");
}

/// <summary>保存当前玩法所属 Mod 的字符串数据。须声明 storage 能力，下次事件从 WorkshopEvent.Saved 读取。</summary>
public static class WorkshopStorage
{
    /// <summary>写入或替换一个持久字符串。同一 Mod 最多保存 32 个键。</summary>
    /// <param name="key">存档键，遵循稳定内容键格式，最多 64 字符。</param>
    /// <param name="value">保存值，UTF-8 编码最多 1024 字节。</param>
    /// <returns>save_set 命令。宿主在成功应用当前批次后写入独立 Mod 存档。</returns>
    public static WorkshopCommand Set(string key, string value) => new("save_set", key, value);

    /// <summary>删除一个已保存的键。</summary>
    /// <param name="key">要删除的存档键。</param>
    /// <returns>save_delete 命令。</returns>
    public static WorkshopCommand Delete(string key) => new("save_delete", key);
}

/// <summary>播放玩法内嵌音频。须声明 audio 能力。</summary>
public static class WorkshopAudio
{
    /// <summary>播放在当前 Mod 的 Assets 中声明的音频。</summary>
    /// <param name="assetId">已声明的音频资源 ID。同一事件批次最多请求播放一次。</param>
    /// <returns>play_sound 命令，音量与播放可用状态服从宿主偏好。</returns>
    public static WorkshopCommand Play(string assetId) => new("play_sound", assetId);
}

/// <summary>调用玩法已有的宿主 AI 连接，并管理玩法对话记录。须声明 ai 能力。</summary>
public static class WorkshopAi
{
    /// <summary>追加一条玩法对话记录，界面保留最近 64 条。</summary>
    /// <param name="role">消息角色。</param>
    /// <param name="text">消息文字，UTF-8 编码最多 8192 字节。</param>
    /// <returns>chat_append 命令。</returns>
    public static WorkshopCommand AppendMessage(WorkshopChatRole role, string text) =>
        new("chat_append", role switch
        {
            WorkshopChatRole.User => "user",
            WorkshopChatRole.Assistant => "assistant",
            WorkshopChatRole.System => "system",
            _ => throw new System.ArgumentOutOfRangeException(nameof(role))
        }, text);

    /// <summary>请求通过玩家已配置的 AI 连接生成一条回复。当前玩法最多四个待完成请求。</summary>
    /// <param name="requestId">请求稳定 ID，完成前须唯一，用于匹配 ai_result 事件。</param>
    /// <param name="prompt">提示文字，UTF-8 编码最多 8192 字节。</param>
    /// <returns>ai_request 命令。结果通过订阅的 ai_result 事件返回。</returns>
    public static WorkshopCommand RequestReply(string requestId, string prompt) => new("ai_request", requestId, prompt);

    /// <summary>取消当前玩法中尚未完成的 AI 请求。</summary>
    /// <param name="requestId">发起请求时的稳定 ID。</param>
    /// <returns>ai_cancel 命令。</returns>
    public static WorkshopCommand Cancel(string requestId) => new("ai_cancel", requestId);
}

/// <summary>玩法对话记录的消息角色。</summary>
public enum WorkshopChatRole
{
    /// <summary>玩家发出的文字。</summary>
    User,
    /// <summary>助手回复。</summary>
    Assistant,
    /// <summary>系统消息。</summary>
    System
}

/// <summary>非玩法 Mod 在 focus_completed 事件中可返回的专注奖励动作。</summary>
public static class WorkshopFocusRewards
{
    /// <summary>请求宿主在专注完成时播放 celebrate 庆祝动作。</summary>
    /// <returns>play_action 命令，仅在非玩法 Mod 的 focus_completed 回调中生效，每批最多一次。</returns>
    public static WorkshopCommand Celebrate() => new("play_action", "celebrate");

    /// <summary>请求宿主在专注完成时显示 hello 对白。</summary>
    /// <returns>show_dialogue 命令，仅在非玩法 Mod 的 focus_completed 回调中生效，每批最多一次。</returns>
    public static WorkshopCommand ShowHello() => new("show_dialogue", "hello");
}
