using System.Globalization;
using System.Text;
using Jiahao.ModSdk;

namespace Jiahao.Example;

// Service configuration and credentials belong to the host, never the plugin.
public sealed class AiChatMod : IWorkshopMod
{
    private const string PromptLabel = "想对嘉豪说什么？";

    public WorkshopModDefinition Describe() => new(
        "ai_chat", "嘉豪 AI 聊天", "玩家配置自己的服务连接后，与嘉豪进行文字聊天。", true,
        new[] { "mode_start", "mode_select", "mode_submit", "ai_result" },
        new[] { "input", "bubble", "storage", "ai" });

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (@event.Name == "mode_start")
        {
            var commands = new List<WorkshopCommand>
            {
                new("mode_title", Value: "嘉豪 AI 聊天"),
                new("mode_text", Value: "展开 AI 连接，填写接口地址、模型和密钥并连接，然后输入你想说的话。")
            };
            if (@event.Saved.TryGetValue("last_reply", out var previous))
                commands.Add(new("chat_append", "assistant", BoundedUtf8(previous, 1024)));
            commands.Add(new("score_set", Value: Turns(@event).ToString(CultureInfo.InvariantCulture)));
            commands.Add(new("mode_input", "prompt", PromptLabel));
            return commands;
        }
        if (@event.Name == "mode_submit" && Field(@event, "input_id") == "prompt")
        {
            var text = Field(@event, "text");
            var previous = @event.Saved.TryGetValue("last_reply", out var saved) ? BoundedUtf8(saved, 1024) : "无";
            return new WorkshopCommand[]
            {
                new("chat_append", "user", BoundedUtf8(text, 8192)),
                new("mode_input", "prompt", PromptLabel),
                new("ai_request", "reply", "你正在扮演桌面伙伴嘉豪。用简短的中文回答。上次回答：" + previous + "\n玩家说：" + BoundedUtf8(text, 6144))
            };
        }
        if (@event.Name == "ai_result")
        {
            if (Field(@event, "error") != "")
                return new[] { new WorkshopCommand("mode_text", Value: "这次请求未完成。请检查连接提示，然后重新发送。") };
            var reply = BoundedUtf8(Field(@event, "text"), 8192);
            var turns = Math.Min(int.MaxValue, (long)Turns(@event) + 1).ToString(CultureInfo.InvariantCulture);
            return new WorkshopCommand[]
            {
                new("chat_append", "assistant", reply),
                new("bubble_say", Value: reply),
                new("save_set", "last_reply", BoundedUtf8(reply, 1024)),
                new("save_set", "turns", turns),
                new("score_set", Value: turns),
                new("mode_text", Value: "可以继续聊天；重开会恢复上次回答的摘要。")
            };
        }
        return Array.Empty<WorkshopCommand>();
    }

    private static string Field(WorkshopEvent @event, string key) => @event.Fields.TryGetValue(key, out var value) ? value : "";
    private static int Turns(WorkshopEvent @event) => @event.Saved.TryGetValue("turns", out var value)
        && long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var turns) ? (int)Math.Clamp(turns, 0, int.MaxValue) : 0;

    private static string BoundedUtf8(string text, int limit)
    {
        var result = new StringBuilder();
        var bytes = 0;
        foreach (var rune in text.EnumerateRunes())
        {
            if (rune.Utf8SequenceLength > limit - bytes) break;
            result.Append(rune.ToString());
            bytes += rune.Utf8SequenceLength;
        }
        return result.ToString();
    }
}
