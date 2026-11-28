using Jiahao.ModSdk;

namespace OddLemon.Example;

public sealed class ChessClubMod : IWorkshopMod
{
    private int designUpdates;
    private bool formReady;

    public WorkshopModDefinition Describe() => new(
        "settings_ui_demo",
        "棋社助手",
        "在设置中添加棋社选项和设计页面，并自定义显示页与音效预览按钮。",
        false,
        new[]
        {
            WorkshopHost.LoadedEvent,
            WorkshopHost.ResultEvent,
            WorkshopSettingsUi.ActionEvent,
            WorkshopSettingsUi.ChangedEvent,
            WorkshopSettingsUi.ErrorEvent
        },
        new[] { WorkshopCapabilities.Host, WorkshopCapabilities.Images, WorkshopCapabilities.Input })
    {
        ApiVersion = WorkshopHost.TypedApiVersion,
        Assets = new[] { new WorkshopAsset("chess", "ChessClub.Chess.jpg") }
    };

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (@event.Name == WorkshopHost.LoadedEvent)
            return new[] { RegisterStep(0) };

        if (WorkshopHost.TryReadResult(@event, out var result))
            return OnHostResult(result);

        if (@event.Name == WorkshopSettingsUi.ChangedEvent)
            return FormStatus("设置已保存。关闭并重新打开页面后仍会保留。", "saved_status");

        if (@event.Name == WorkshopSettingsUi.ErrorEvent)
            return FormStatus("设置保存失败，请重试。", "failed_status");

        if (@event.Name != WorkshopSettingsUi.ActionEvent)
            return Array.Empty<WorkshopCommand>();

        var pageId = @event.Fields.GetValueOrDefault("id", "");
        var controlId = @event.Fields.GetValueOrDefault("control_id", "");
        if (pageId == "club_settings" && controlId == "form_check")
            return new[] { WorkshopSettings.List("read_saved_settings") };

        if (pageId == "club_settings" && controlId == "form_design")
            return new[] { WorkshopSettingsUi.Open("open_design", "club_design") };

        if (pageId == "club_design" && controlId == "design_action")
        {
            designUpdates++;
            return new[]
            {
                WorkshopSettingsUi.UpdateControl("update_design", "club_design", "design_status",
                    new WorkshopSettingsControlChanges { Text = $"已通过公开 SDK 更新设计 {designUpdates} 次" })
            };
        }

        if (pageId == "preview_style")
        {
            return new[]
            {
                WorkshopSettingsUi.RegisterPage("replace_display", "redraw", "棋社全页设计",
                    RedrawTree(), surface: WorkshopSettingsUi.Design,
                    placement: WorkshopSettingsUi.Replace, target: "display",
                    hostSettingIds: new[] { "interface_scale", "jiahao_scale", "locale" })
            };
        }

        return Array.Empty<WorkshopCommand>();
    }

    private IReadOnlyList<WorkshopCommand> OnHostResult(WorkshopHostResult result)
    {
        if (!result.Ok)
        {
            return formReady && result.RequestId != "request_error_status"
                ? FormStatus($"操作失败，错误代码 {result.Error}", "request_error_status")
                : Array.Empty<WorkshopCommand>();
        }

        if (result.RequestId.StartsWith("register_")
            && int.TryParse(result.RequestId[9..], out var step))
        {
            if (step == 3) formReady = true;
            return step < 6
                ? new[] { RegisterStep(step + 1) }
                : new[] { WorkshopSettingsUi.Open("open_settings", "club_settings") };
        }

        if (result.RequestId == "replace_display")
            return new[] { WorkshopSettingsUi.Open("open_redraw", "redraw") };

        if (result.RequestId == "read_saved_settings")
        {
            var saved = result.Data.GetProperty("settings").EnumerateArray()
                .Select(setting => $"{setting.GetProperty("label").GetString()} {setting.GetProperty("value")}");
            return FormStatus(string.Join(" · ", saved), "readback_status");
        }

        return Array.Empty<WorkshopCommand>();
    }

    private static WorkshopCommand RegisterStep(int step) => step switch
    {
        0 => WorkshopSettingsUi.RegisterSetting("register_0", "club_enabled", "启用棋社提示", true),
        1 => WorkshopSettingsUi.RegisterSetting("register_1", "club_rounds", "每轮对局数量", 3),
        2 => WorkshopSettingsUi.RegisterSetting("register_2", "club_name", "棋社昵称", "嘉豪棋手"),
        3 => WorkshopSettingsUi.RegisterPage("register_3", "club_settings", "棋社设置", FormTree(),
            settingIds: new[] { "club_enabled", "club_rounds", "club_name" },
            hostSettingIds: new[] { "bubble_enabled" }),
        4 => WorkshopSettingsUi.RegisterPage("register_4", "club_design", "棋社设计", DesignTree(),
            surface: WorkshopSettingsUi.Design, hostSettingIds: new[] { "interface_scale" }),
        5 => WorkshopSettingsUi.RegisterPage("register_5", "display_section", "棋社附加显示", SectionTree(),
            surface: WorkshopSettingsUi.Design, placement: WorkshopSettingsUi.Section, target: "display"),
        _ => WorkshopSettingsUi.Override("register_6", "preview_style", "sfx_preview",
            new WorkshopSettingsControlOverride(Text: "棋社设计预览", Tooltip: "打开棋社全页重绘",
                IconAsset: "chess", ActionId: "open_club_design"))
    };

    private static WorkshopCommand[] FormStatus(string text, string requestId) => new[]
    {
        WorkshopSettingsUi.UpdateControl(requestId, "club_settings", "form_status", new WorkshopSettingsControlChanges { Text = text })
    };

    private static WorkshopSettingsControl FormTree() => new("form_root", WorkshopSettingsControlType.Column)
    {
        Width = 540,
        Children = new WorkshopSettingsControl[]
        {
            new("form_title", WorkshopSettingsControlType.Label) { Text = "棋社的个人设置", Tone = WorkshopSettingsTone.Title },
            new("form_hint", WorkshopSettingsControlType.Text) { Text = "修改棋社选项后会自动保存。文本输入按 Enter 提交。" },
            new("form_status", WorkshopSettingsControlType.Text) { Text = "", Tone = WorkshopSettingsTone.Muted },
            new("form_check", WorkshopSettingsControlType.Button) { Text = "检查保存的选项", Width = 260, Height = 44 },
            new("form_design", WorkshopSettingsControlType.Button) { Text = "打开设计工作台", Width = 260, Height = 44 }
        }
    };

    private static WorkshopSettingsControl DesignTree() => new("design_root", WorkshopSettingsControlType.Column)
    {
        Width = 540,
        Children = new WorkshopSettingsControl[]
        {
            new("design_title", WorkshopSettingsControlType.Label) { Text = "棋社设计工作台", Tone = WorkshopSettingsTone.Title },
            new("design_art", WorkshopSettingsControlType.Image) { AssetId = "chess", Width = 400, Height = 130, Fit = WorkshopSettingsImageFit.Contain },
            new("design_canvas", WorkshopSettingsControlType.Canvas)
            {
                Width = 480, Height = 72, Background = "#202632",
                Primitives = new WorkshopSettingsPrimitive[]
                {
                    new("canvas_text", WorkshopSettingsPrimitiveKind.Text, 16, 32) { Text = "棋社设计画布", Color = "#FFD278" }
                }
            },
            new("design_status", WorkshopSettingsControlType.Label) { Text = "等待设计操作", Tone = WorkshopSettingsTone.Accent },
            new("design_action", WorkshopSettingsControlType.Button) { Text = "更新设计内容", Width = 260, Height = 44 }
        }
    };

    private static WorkshopSettingsControl SectionTree() => new("section_root", WorkshopSettingsControlType.Column)
    {
        Width = 540,
        Children = new WorkshopSettingsControl[]
        {
            new("section_title", WorkshopSettingsControlType.Label) { Text = "来自棋社助手的显示区块", Tone = WorkshopSettingsTone.Title },
            new("section_text", WorkshopSettingsControlType.Text) { Text = "这个区块插在原有的显示页面里。" }
        }
    };

    private static WorkshopSettingsControl RedrawTree() => new("redraw_root", WorkshopSettingsControlType.Column)
    {
        Width = 540,
        Children = new WorkshopSettingsControl[]
        {
            new("redraw_title", WorkshopSettingsControlType.Label) { Text = "棋社全页设计", Tone = WorkshopSettingsTone.Title },
            new("redraw_art", WorkshopSettingsControlType.Image) { AssetId = "chess", Width = 440, Height = 160, Fit = WorkshopSettingsImageFit.Contain },
            new("redraw_hint", WorkshopSettingsControlType.Text) { Text = "显示页的内容已由棋社助手重绘。上方的倍率和语言选项会保存到游戏设置。" }
        }
    };
}
