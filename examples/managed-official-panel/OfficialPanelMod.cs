using Jiahao.ModSdk;

namespace Jiahao.Example;

/// <summary>在标准背包窗口中添加归属当前 Mod 的作者页签。</summary>
public sealed class OfficialPanelMod : IWorkshopMod
{
    private const string PanelId = "notes";
    private int marks;
    private string note = "社区明信片";

    public WorkshopModDefinition Describe() => new(
        "official_panel", "背包社区页", "在背包窗口添加自己的按钮和输入框。", false,
        new[] { WorkshopHost.LoadedEvent, WorkshopHost.ResultEvent, WorkshopEvents.WindowExtensionAction, WorkshopEvents.WindowExtensionSubmit },
        new[] { WorkshopHost.Capability })
    {
        ApiVersion = WorkshopHost.TypedApiVersion
    };

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (@event.Name == WorkshopHost.LoadedEvent)
            return [WorkshopWindowExtensions.Register("register_panel", PanelId,
                WorkshopWindowTarget.Inventory, "社区手记", text: "正在准备社区手记…",
                actions: new[] { new WorkshopExtensionAction("mark", "标记一次") },
                inputs: new[] { new WorkshopExtensionInput("note", "手记名称", "输入名称后按回车") })];
        if (WorkshopHost.TryReadResult(@event, out var result))
            return result.Ok && result.RequestId == "register_panel" ? UpdatePanel() : [];
        if (@event.Fields.GetValueOrDefault("extension_id") != PanelId) return [];
        if (@event.Name == WorkshopEvents.WindowExtensionAction && @event.Fields.GetValueOrDefault("action_id") == "mark")
        {
            marks = checked(marks + 1);
            return UpdatePanel();
        }
        if (@event.Name == WorkshopEvents.WindowExtensionSubmit && @event.Fields.GetValueOrDefault("input_id") == "note")
        {
            note = @event.Fields.GetValueOrDefault("text", "").Trim();
            if (note.Length == 0) note = "社区明信片";
            return UpdatePanel();
        }
        return [];
    }

    private WorkshopCommand[] UpdatePanel() =>
        [WorkshopWindowExtensions.Update("update_panel", PanelId,
            text: $"{note} · 本次已标记 {marks} 次。")];
}
