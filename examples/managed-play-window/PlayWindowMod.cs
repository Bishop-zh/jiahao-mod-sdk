using System;
using System.Collections.Generic;
using System.Globalization;
using Jiahao.ModSdk;

namespace OddLemon.Example;

/// <summary>演示独立窗口、可调整大小的牌桌、指针命中和窗口级计时。</summary>
public sealed class PlayWindowMod : IWorkshopMod
{
    private const string WindowId = "late_night_table";
    private static readonly string[] CardNames = { "A", "K", "Q", "J", "10" };
    private static readonly IReadOnlyList<WorkshopCommand> NoCommands = Array.Empty<WorkshopCommand>();
    private readonly bool[] usedCards = new bool[CardNames.Length];
    private WorkshopCanvasWindowLayout? layout;
    private int selectedCard = -1;
    private int playedCards;
    private double elapsed;
    private long requestSequence;
    private string hint = "先选择一张手牌，再出牌或弃牌。";

    public WorkshopModDefinition Describe() => new(
        "canvas_window_table", "夜场牌局", "从 HOHO 棋牌打开一张独立牌桌。", false,
        new[] { WorkshopEvents.ModLoaded, WorkshopEvents.MenuAction, WorkshopEvents.HostResult,
            WorkshopEvents.CanvasWindowResized, WorkshopEvents.CanvasWindowPointer,
            WorkshopEvents.CanvasWindowTick, WorkshopEvents.CanvasWindowClosed },
        new[] { WorkshopCapabilities.Host, WorkshopCapabilities.Canvas, WorkshopCapabilities.Timers,
            WorkshopCapabilities.Bubble })
    {
        ApiVersion = WorkshopHost.ApiVersion15
    };

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (@event.Name == WorkshopEvents.ModLoaded)
            return new[] { WorkshopHost.CheckOperation("check_open", WorkshopCanvasWindows.OpenOperation) };

        if (@event.Name == WorkshopEvents.MenuAction
            && @event.Fields.GetValueOrDefault("menu_id") == WindowId
            && @event.Fields.GetValueOrDefault("action_id") == WindowId)
            return new[] { WorkshopCanvasWindows.Open(NextRequest(), WindowId, "夜场牌局", new(920, 660), new(560, 360)) };

        if (WorkshopHost.TryReadResult(@event, out var result))
            return OnHostResult(result);

        if (layout is not { } current || !WorkshopCanvasWindows.TryReadSession(@event, out var session)
            || session != current.Session) return NoCommands;

        if (@event.Name == WorkshopEvents.CanvasWindowClosed)
        {
            layout = null;
            return NoCommands;
        }
        if (WorkshopCanvasWindows.TryReadResized(@event, out var resized) && resized.Revision > current.Revision)
        {
            layout = resized;
            return new[] { DrawTable(resized) };
        }
        if (@event.Name == WorkshopEvents.CanvasWindowTick && ReadNumber(@event, "elapsed", out var seconds))
        {
            elapsed = Math.Max(0, seconds);
            return new[] { DrawTable(current) };
        }
        if (@event.Name == WorkshopEvents.CanvasWindowPointer && HandleClick(@event, current))
            return new[] { DrawTable(current) };
        return NoCommands;
    }

    private IReadOnlyList<WorkshopCommand> OnHostResult(WorkshopHostResult result)
    {
        if (result.RequestId == "check_open")
        {
            if (!result.Ok || !result.Data.TryGetProperty("supported", out var supported)
                || supported.ValueKind != System.Text.Json.JsonValueKind.True) return NoCommands;
            return new[] { WorkshopMenu.RegisterTree("register_hoho", WindowId,
                new[] { new WorkshopMenuItem(WindowId, "夜场牌局") }, WorkshopMenuTarget.Hoho) };
        }
        if (!result.Ok)
        {
            if (result.Error is "stale_session" or "stale_layout") return NoCommands;
            return new[] { WorkshopMode.Say($"夜场牌局：{result.Error}") };
        }
        if (!WorkshopCanvasWindows.TryReadOpened(result, out var opened) || opened.Session.WindowId != WindowId)
            return NoCommands;

        if (layout is { } current && current.Session == opened.Session)
        {
            if (opened.Revision <= current.Revision) return NoCommands;
            layout = opened;
            return new[] { DrawTable(opened) };
        }
        layout = opened;
        ResetHand();
        playedCards = 0;
        elapsed = 0;
        return new[] { DrawTable(opened), WorkshopCanvasWindows.SetTicks(NextRequest(), opened.Session, 1) };
    }

    private WorkshopCommand DrawTable(WorkshopCanvasWindowLayout current)
    {
        var size = current.ContentSize;
        var commands = new List<WorkshopCommand>
        {
            WorkshopCanvas.Clear("#142421"),
            WorkshopCanvas.DrawText("title", "夜场牌局", size.Width * .07, size.Height * .10, "#F8D995"),
            WorkshopCanvas.DrawText("status", $"出牌 {playedCards} 张   |   {elapsed:F0} 秒", size.Width * .07, size.Height * .18, "#CAD9D3"),
            WorkshopCanvas.DrawText("hint", hint, size.Width * .07, size.Height * .26, "#FFFFFF")
        };
        for (var index = 0; index < CardNames.Length; index++)
        {
            var card = CardAt(size, index);
            DrawTile(commands, $"card_{index}", card, usedCards[index] ? "·" : CardNames[index],
                usedCards[index] ? "#27413D" : selectedCard == index ? "#B37C35" : "#375650");
        }
        DrawTile(commands, "play", ActionAt(size, 0), "出牌", "#355F50");
        DrawTile(commands, "discard", ActionAt(size, 1), "弃牌", "#734747");
        DrawTile(commands, "reset", ActionAt(size, 2), "重新发牌", "#3C4C60");
        return WorkshopCanvasWindows.Draw(NextRequest(), current, commands);
    }

    private bool HandleClick(WorkshopEvent @event, WorkshopCanvasWindowLayout current)
    {
        if (@event.Fields.GetValueOrDefault("action") != "left" || @event.Fields.GetValueOrDefault("pressed") != "true"
            || @event.Fields.GetValueOrDefault("layout_revision") != current.Revision.ToString(CultureInfo.InvariantCulture)
            || !ReadNumber(@event, "x", out var x) || !ReadNumber(@event, "y", out var y)) return false;
        var size = current.ContentSize;
        for (var index = 0; index < CardNames.Length; index++)
        {
            if (usedCards[index] || !CardAt(size, index).Contains(x, y)) continue;
            selectedCard = index;
            hint = $"已选中 {CardNames[index]}。";
            return true;
        }
        if (ActionAt(size, 2).Contains(x, y))
        {
            ResetHand();
            return true;
        }
        var play = ActionAt(size, 0).Contains(x, y);
        if (!play && !ActionAt(size, 1).Contains(x, y)) return false;
        if (selectedCard < 0)
        {
            hint = "请先选择一张可用的手牌。";
            return true;
        }
        usedCards[selectedCard] = true;
        if (play) playedCards++;
        hint = $"已{(play ? "出牌" : "弃牌")} {CardNames[selectedCard]}。";
        selectedCard = -1;
        if (Array.IndexOf(usedCards, false) < 0) hint = "手牌已用完，可以重新发牌。";
        return true;
    }

    private void ResetHand()
    {
        Array.Clear(usedCards);
        selectedCard = -1;
        hint = "先选择一张手牌，再出牌或弃牌。";
    }

    private string NextRequest() => $"table_{++requestSequence}";

    private static Tile CardAt(WorkshopCanvasWindowSize size, int index) =>
        new(size.Width * (.07 + .174 * index), size.Height * .36, size.Width * .155, size.Height * .33);

    private static Tile ActionAt(WorkshopCanvasWindowSize size, int index) =>
        new(size.Width * (.07 + .29 * index), size.Height * .78, size.Width * .26, size.Height * .15);

    private static void DrawTile(List<WorkshopCommand> commands, string id, Tile tile, string label, string color)
    {
        commands.Add(WorkshopCanvas.DrawRectangle(id, tile.X, tile.Y, tile.Width, tile.Height, color));
        commands.Add(WorkshopCanvas.DrawText(id + "_label", label, tile.X + tile.Width * .12,
            tile.Y + tile.Height * .42, "#FFFFFF"));
    }

    private static bool ReadNumber(WorkshopEvent @event, string key, out double number) =>
        double.TryParse(@event.Fields.GetValueOrDefault(key), NumberStyles.Float, CultureInfo.InvariantCulture, out number)
        && double.IsFinite(number);

    private readonly record struct Tile(double X, double Y, double Width, double Height)
    {
        public bool Contains(double x, double y) => x >= X && x < X + Width && y >= Y && y < Y + Height;
    }
}
