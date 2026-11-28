using System.Globalization;
using System.Text.Json;
using Jiahao.ModSdk;

namespace OddLemon.Example;

/// <summary>通过公开 SDK 扩展右键菜单、桌宠快捷按钮、状态行和头顶名牌。</summary>
public sealed class DesktopClubMod : IWorkshopMod
{
    private int visits;
    private bool ready;

    public WorkshopModDefinition Describe() => new(
        "desktop_club", "棋社桌面助手", "从右键菜单或桌宠按钮记录互动，查看正式状态，并显示棋社徽记。", false,
        new[]
        {
            WorkshopHost.LoadedEvent,
            WorkshopHost.ResultEvent,
            WorkshopMenu.ActionEvent,
            WorkshopPetUi.ActionEvent
        },
        new[] { WorkshopCapabilities.Host, WorkshopCapabilities.Images, WorkshopCapabilities.Bubble })
    {
        ApiVersion = WorkshopHost.TypedApiVersion,
        Assets = new[] { new WorkshopAsset("chess", "DesktopClub.Chess.jpg") }
    };

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (@event.Name == WorkshopHost.LoadedEvent)
            return new[] { RegisterStep(0) };

        if (WorkshopHost.TryReadResult(@event, out var result))
            return OnHostResult(result);

        if (!ready || !IsOwnAction(@event))
            return Array.Empty<WorkshopCommand>();

        return @event.Fields.GetValueOrDefault("action_id", "") switch
        {
            "record_visit" => RecordVisit(),
            "read_snapshot" => new[] { WorkshopPetUi.Snapshot("read_snapshot") },
            "reset_visits" => ResetVisits(),
            _ => Array.Empty<WorkshopCommand>()
        };
    }

    private IReadOnlyList<WorkshopCommand> OnHostResult(WorkshopHostResult result)
    {
        if (!result.Ok)
            return new[] { WorkshopMode.Say($"棋社助手暂时无法完成操作，错误代码 {result.Error}。") };

        if (result.RequestId.StartsWith("register_")
            && int.TryParse(result.RequestId[9..], out var step))
        {
            if (step < 6)
                return new[] { RegisterStep(step + 1) };
            ready = true;
            return new[] { WorkshopPetUi.Snapshot("initial_snapshot") };
        }

        if (result.RequestId is "initial_snapshot" or "read_snapshot")
        {
            var haoyi = result.Data.GetProperty("current_haoyi").GetInt64();
            var commands = new List<WorkshopCommand>
            {
                WorkshopPetUi.RegisterStatusRow("update_official_haoyi", "official_haoyi",
                    new WorkshopPetStatusRow("豪逸快照", haoyi.ToString(CultureInfo.InvariantCulture), Accent: "#FFD278"))
            };
            if (result.RequestId == "read_snapshot")
                commands.Add(WorkshopMode.Say(DescribeOfficialSnapshot(result.Data)));
            return commands;
        }

        return Array.Empty<WorkshopCommand>();
    }

    private WorkshopCommand RegisterStep(int step) => step switch
    {
        0 => WorkshopMenu.RegisterTree("register_0", "club_main", new[]
        {
            new WorkshopMenuItem("club_tools", "棋社助手", Children: new[]
            {
                new WorkshopMenuItem("record_visit", "记录一次互动"),
                new WorkshopMenuItem("club_status", "查看与管理", Children: new[]
                {
                    new WorkshopMenuItem("read_snapshot", "查看正式状态"),
                    new WorkshopMenuItem("reset_visits", "清零互动计数")
                })
            })
        }),
        1 => WorkshopMenu.RegisterTree("register_1", "club_hoho", new[]
        {
            new WorkshopMenuItem("club_games", "棋社", Children: new[]
            {
                new WorkshopMenuItem("record_visit", "记录一次互动"),
                new WorkshopMenuItem("read_snapshot", "查看正式状态")
            })
        }, target: WorkshopMenuTarget.Hoho),
        2 => WorkshopPetUi.RegisterQuickButton("register_2", "club_button",
            new WorkshopPetButton("棋社", ActionId: "record_visit", Tooltip: "记录一次棋社互动", IconAsset: "chess")),
        3 => WorkshopPetUi.OverrideOfficialButton("register_3", "dialogue_style",
            new WorkshopPetButtonStyle("dialogue", Tooltip: "和嘉豪聊聊 · 棋社主题", IconAsset: "chess")),
        4 => VisitStatus("register_4"),
        5 => WorkshopPetUi.RegisterStatusRow("register_5", "official_haoyi",
            new WorkshopPetStatusRow("豪逸快照", "读取中", Accent: "#FFD278")),
        _ => Nameplate("register_6")
    };

    private static bool IsOwnAction(WorkshopEvent @event)
    {
        if (@event.Name == WorkshopPetUi.ActionEvent)
            return @event.Fields.GetValueOrDefault("id", "") == "club_button";
        return @event.Name == WorkshopMenu.ActionEvent
            && @event.Fields.GetValueOrDefault("menu_id", "") is "club_main" or "club_hoho";
    }

    private IReadOnlyList<WorkshopCommand> RecordVisit()
    {
        if (visits < int.MaxValue)
            visits++;
        return new[] { VisitStatus("record_visit_status"), Nameplate("record_visit_badge") };
    }

    private IReadOnlyList<WorkshopCommand> ResetVisits()
    {
        visits = 0;
        return new[] { VisitStatus("reset_visit_status"), Nameplate("reset_visit_badge") };
    }

    private WorkshopCommand VisitStatus(string requestId) =>
        WorkshopPetUi.RegisterStatusRow(requestId, "visits",
            new WorkshopPetStatusRow("棋社互动", $"{visits} 次", IconAsset: "chess", Accent: "#86D8FF"));

    private WorkshopCommand Nameplate(string requestId) =>
        WorkshopPetUi.RegisterNameplate(requestId, "club_badge",
            new WorkshopPetNameplate(Subtitle: $"棋社成员 · {visits} 次互动", LogoAsset: "chess", Accent: "#86D8FF"));

    private static string DescribeOfficialSnapshot(JsonElement snapshot)
    {
        var rank = snapshot.GetProperty("rank_title").GetString();
        var haoyi = snapshot.GetProperty("current_haoyi").GetInt64();
        var dollars = snapshot.GetProperty("dollars_tenths").GetInt64() / 10m;
        return $"当前豪格 {rank}，豪逸 {haoyi}，刀乐 {dollars.ToString("0.0", CultureInfo.InvariantCulture)}。";
    }

}
