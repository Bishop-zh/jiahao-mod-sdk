using System.Globalization;
using Jiahao.ModSdk;

namespace Jiahao.Example;

public sealed class DiceGameMod : IWorkshopMod
{
    private int _round;
    private int _score;
    private Random? _rolls;

    public WorkshopModDefinition Describe() => new(
        "dice_game", "五轮骰子挑战", "掷五次骰子，挑战并保存最高总分。", true,
        new[]
        {
            WorkshopEvents.ModeStart,
            WorkshopEvents.ModeSelect,
            WorkshopEvents.Tick,
            WorkshopEvents.Timer,
            WorkshopEvents.ModeKey,
            WorkshopEvents.ModePointer
        },
        new[]
        {
            WorkshopCapabilities.Storage,
            WorkshopCapabilities.Canvas,
            WorkshopCapabilities.Timers,
            WorkshopCapabilities.Input
        })
    {
        ApiVersion = WorkshopHost.TypedApiVersion
    };

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (@event.Name == WorkshopEvents.ModeStart)
        {
            _round = 0;
            _score = 0;
            int.TryParse(Field(@event, "random_seed"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var seed);
            _rolls = new Random(seed);
            return new WorkshopCommand[]
            {
                WorkshopMode.SetTitle("五轮骰子挑战"),
                WorkshopMode.SetText("掷五次骰子，挑战最高总分。历史最高：" + SavedBest(@event)),
                WorkshopMode.AddChoice("roll", "掷骰子"),
                Progress(0),
                WorkshopCanvas.Clear("#171D2B"),
                WorkshopCanvas.DrawText("hint", "掷五次骰子", x: 24, y: 48, color: "#FFE1A0"),
                WorkshopTimers.Start("hint", seconds: 5),
                WorkshopTimers.StartTicks(frequencyHz: 10)
            };
        }
        if (_rolls is null || _round >= 5) return Array.Empty<WorkshopCommand>();
        if (@event.Name == WorkshopEvents.Tick)
        {
            double.TryParse(Field(@event, "elapsed"), NumberStyles.Float, CultureInfo.InvariantCulture, out var elapsed);
            if (!double.IsFinite(elapsed) || elapsed < 0) elapsed = 0;
            // 先取余再相乘，确保经过时间很大时结果仍为有限值。
            var x = 20 + (elapsed % (560.0 / 30.0)) * 30;
            return new[] { WorkshopCanvas.DrawRectangle("marker", x, y: 100, width: 32, height: 32, color: "#F6C969") };
        }
        if (@event.Name == WorkshopEvents.Timer)
            return new[] { WorkshopMode.SetText("每次点数会计入总分；最高分保存在这个 Mod 自己的存档里。") };
        if (@event.Name != WorkshopEvents.ModeSelect || Field(@event, "choice_id") != "roll")
            return Array.Empty<WorkshopCommand>();
        var dice = _rolls.Next(1, 7);
        _round++;
        _score += dice;
        var commands = new List<WorkshopCommand>
        {
            WorkshopMode.SetScore(_score),
            Progress(_round),
            WorkshopMode.SetText($"这次掷出了 {dice} 点。")
        };
        if (_round == 5)
        {
            if (_score > SavedBest(@event))
                commands.Add(WorkshopStorage.Set("best", _score.ToString(CultureInfo.InvariantCulture)));
            commands.Add(WorkshopMode.End($"挑战完成，总分：{_score}"));
        }
        else commands.Add(WorkshopMode.AddChoice("roll", "再掷一次"));
        return commands;
    }

    private static WorkshopCommand Progress(int value) => WorkshopMode.SetProgress(value, maximum: 5);
    private static string Field(WorkshopEvent @event, string key) => @event.Fields.TryGetValue(key, out var value) ? value : "";
    private static int SavedBest(WorkshopEvent @event) => @event.Saved.TryGetValue("best", out var value)
        && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var best) ? Math.Clamp(best, 0, 30) : 0;
}
