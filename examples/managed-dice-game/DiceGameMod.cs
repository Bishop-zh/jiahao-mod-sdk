using System.Globalization;
using System.Text.Json;
using Jiahao.ModSdk;

namespace Jiahao.Example;

public sealed class DiceGameMod : IWorkshopMod
{
    private int _round;
    private int _score;
    private Random? _rolls;

    public WorkshopModDefinition Describe() => new(
        "dice_game", "五轮骰子挑战", "掷五次骰子，挑战并保存最高总分。", true,
        new[] { "mode_start", "mode_select", "tick", "timer", "mode_key", "mode_pointer" },
        new[] { "storage", "canvas", "timers", "input" });

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (@event.Name == "mode_start")
        {
            _round = 0;
            _score = 0;
            int.TryParse(Field(@event, "random_seed"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var seed);
            _rolls = new Random(seed);
            return new WorkshopCommand[]
            {
                new("mode_title", Value: "五轮骰子挑战"),
                new("mode_text", Value: "掷五次骰子，挑战最高总分。历史最高：" + SavedBest(@event)),
                new("mode_choice", "roll", "掷骰子"),
                Progress(0),
                new("canvas_clear", Value: "#171D2B"),
                new("canvas_text", "hint", JsonSerializer.Serialize(new { text = "Roll five times", x = 24, y = 48, color = "#FFE1A0" })),
                new("timer_set", "hint", "5"),
                new("tick_start", Value: "10")
            };
        }
        if (_rolls is null || _round >= 5) return Array.Empty<WorkshopCommand>();
        if (@event.Name == "tick")
        {
            double.TryParse(Field(@event, "elapsed"), NumberStyles.Float, CultureInfo.InvariantCulture, out var elapsed);
            if (!double.IsFinite(elapsed) || elapsed < 0) elapsed = 0;
            // Reduce before multiplying so even a huge elapsed value stays finite.
            var x = 20 + (elapsed % (560.0 / 30.0)) * 30;
            return new[] { new WorkshopCommand("canvas_rect", "marker", JsonSerializer.Serialize(new { x, y = 100, w = 32, h = 32, color = "#F6C969" })) };
        }
        if (@event.Name == "timer")
            return new[] { new WorkshopCommand("mode_text", Value: "每次点数会计入总分；最高分保存在这个 Mod 自己的存档里。") };
        if (@event.Name != "mode_select" || Field(@event, "choice_id") != "roll")
            return Array.Empty<WorkshopCommand>();
        var dice = _rolls.Next(1, 7);
        _round++;
        _score += dice;
        var commands = new List<WorkshopCommand>
        {
            new("score_set", Value: _score.ToString(CultureInfo.InvariantCulture)),
            Progress(_round),
            new("mode_text", Value: $"这次掷出了 {dice} 点。")
        };
        if (_round == 5)
        {
            if (_score > SavedBest(@event))
                commands.Add(new("save_set", "best", _score.ToString(CultureInfo.InvariantCulture)));
            commands.Add(new("mode_end", Value: $"挑战完成，总分：{_score}"));
        }
        else commands.Add(new("mode_choice", "roll", "再掷一次"));
        return commands;
    }

    private static WorkshopCommand Progress(int value) => new("mode_progress", Value: JsonSerializer.Serialize(new { value, max = 5 }));
    private static string Field(WorkshopEvent @event, string key) => @event.Fields.TryGetValue(key, out var value) ? value : "";
    private static int SavedBest(WorkshopEvent @event) => @event.Saved.TryGetValue("best", out var value)
        && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var best) ? Math.Clamp(best, 0, 30) : 0;
}
