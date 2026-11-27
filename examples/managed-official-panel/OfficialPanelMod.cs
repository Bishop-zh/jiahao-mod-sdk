using Jiahao.ModSdk;

namespace Jiahao.Example;

/// <summary>An owner-scoped author tab hosted inside the standard inventory window.</summary>
public sealed class OfficialPanelMod : IWorkshopMod
{
    private const string PanelId = "notes";
    private int marks;
    private string note = "社区明信片";

    public WorkshopModDefinition Describe() => new(
        "official_panel", "背包社区页", "在背包窗口添加自己的按钮和输入框。", false,
        new[] { WorkshopHost.LoadedEvent, WorkshopHost.ResultEvent, "window_extension_action", "window_extension_submit" },
        new[] { WorkshopHost.Capability });

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (@event.Name == WorkshopHost.LoadedEvent)
            return [WorkshopHost.Request("register_panel", "window_extension.register", new
            {
                Id = PanelId,
                FeatureId = "inventory",
                Title = "社区手记",
                Text = "正在准备社区手记…",
                Actions = new[] { new { Id = "mark", Label = "标记一次" } },
                Inputs = new[] { new { Id = "note", Label = "手记名称", Placeholder = "输入名称后按回车" } }
            })];
        if (WorkshopHost.TryReadResult(@event, out var result))
            return result.Ok && result.RequestId == "register_panel" ? UpdatePanel() : [];
        if (@event.Fields.GetValueOrDefault("extension_id") != PanelId) return [];
        if (@event.Name == "window_extension_action" && @event.Fields.GetValueOrDefault("action_id") == "mark")
        {
            marks = checked(marks + 1);
            return UpdatePanel();
        }
        if (@event.Name == "window_extension_submit" && @event.Fields.GetValueOrDefault("input_id") == "note")
        {
            note = @event.Fields.GetValueOrDefault("text", "").Trim();
            if (note.Length == 0) note = "社区明信片";
            return UpdatePanel();
        }
        return [];
    }

    private WorkshopCommand[] UpdatePanel() =>
        [WorkshopHost.Request("update_panel", "window_extension.update", new
        {
            Id = PanelId,
            Text = $"{note} · 本次已标记 {marks} 次。"
        })];
}
