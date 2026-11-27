using Jiahao.ModSdk;

namespace Jiahao.Example;

// Runtime state belongs to this plugin instance.
public sealed class FocusRewardMod : IWorkshopMod
{
    private int _completedModuloThree;

    public WorkshopModDefinition Describe() => new(
        "focus_reward", "专注奖励", "每完成三次专注，嘉豪庆祝并打个招呼。", false,
        new[] { "focus_completed" }, Array.Empty<string>());

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (@event.Name != "focus_completed") return Array.Empty<WorkshopCommand>();
        _completedModuloThree = (_completedModuloThree + 1) % 3;
        return _completedModuloThree == 0
            ? new[] { new WorkshopCommand("play_action", "celebrate"), new WorkshopCommand("show_dialogue", "hello") }
            : Array.Empty<WorkshopCommand>();
    }
}
