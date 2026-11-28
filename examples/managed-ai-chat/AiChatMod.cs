using System.Globalization;
using System.Text;
using Jiahao.ModSdk;

namespace Jiahao.Example;

// 服务连接配置和凭证由宿主管理。
public sealed class AiChatMod : IWorkshopMod
{
    private const string PromptLabel = "想对嘉豪说什么？";

    public WorkshopModDefinition Describe() => new(
        "ai_chat", "嘉豪 AI 聊天", "玩家配置自己的服务连接后，与嘉豪进行文字聊天。", true,
        new[]
        {
            WorkshopEvents.ModeStart,
            WorkshopEvents.ModeSelect,
            WorkshopEvents.ModeSubmit,
            WorkshopEvents.AiResult
        },
        new[]
        {
            WorkshopCapabilities.Input,
            WorkshopCapabilities.Bubble,
            WorkshopCapabilities.Storage,
            WorkshopCapabilities.Ai
        })
    {
        ApiVersion = WorkshopHost.TypedApiVersion
    };

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (@event.Name == WorkshopEvents.ModeStart)
        {
            var commands = new List<WorkshopCommand>
            {
                WorkshopMode.SetTitle("嘉豪 AI 聊天"),
                WorkshopMode.SetText("展开 AI 连接，填写接口地址、模型和密钥并连接，然后输入你想说的话。")
            };
            if (@event.Saved.TryGetValue("last_reply", out var previous))
                commands.Add(WorkshopAi.AppendMessage(WorkshopChatRole.Assistant, BoundedUtf8(previous, 1024)));
            commands.Add(WorkshopMode.SetScore(Turns(@event)));
            commands.Add(WorkshopMode.AddInput("prompt", PromptLabel));
            return commands;
        }
        if (@event.Name == WorkshopEvents.ModeSubmit && Field(@event, "input_id") == "prompt")
        {
            var text = Field(@event, "text");
            var previous = @event.Saved.TryGetValue("last_reply", out var saved) ? BoundedUtf8(saved, 1024) : "无";
            return new WorkshopCommand[]
            {
                WorkshopAi.AppendMessage(WorkshopChatRole.User, BoundedUtf8(text, 8192)),
                WorkshopMode.AddInput("prompt", PromptLabel),
                WorkshopAi.RequestReply("reply", "你正在扮演桌面伙伴嘉豪。用简短的中文回答。上次回答：" + previous + "\n玩家说：" + BoundedUtf8(text, 6144))
            };
        }
        if (@event.Name == WorkshopEvents.AiResult)
        {
            if (Field(@event, "error") != "")
                return new[] { WorkshopMode.SetText("这次请求未完成。请检查连接提示，然后重新发送。") };
            var reply = BoundedUtf8(Field(@event, "text"), 8192);
            var turns = (int)Math.Min(int.MaxValue, (long)Turns(@event) + 1);
            return new WorkshopCommand[]
            {
                WorkshopAi.AppendMessage(WorkshopChatRole.Assistant, reply),
                WorkshopMode.Say(reply),
                WorkshopStorage.Set("last_reply", BoundedUtf8(reply, 1024)),
                WorkshopStorage.Set("turns", turns.ToString(CultureInfo.InvariantCulture)),
                WorkshopMode.SetScore(turns),
                WorkshopMode.SetText("可以继续聊天；重开会恢复上次回答的摘要。")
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
