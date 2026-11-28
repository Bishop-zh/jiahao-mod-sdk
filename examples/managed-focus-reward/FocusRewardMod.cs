using Jiahao.ModSdk;

namespace Jiahao.Example;

// 运行状态保存在当前插件实例中。
public sealed class FocusRewardMod : IWorkshopMod
{
    private int _completedModuloThree;

    public WorkshopModDefinition Describe() => new(
        "focus_reward", "专注奖励", "每完成三次专注，嘉豪庆祝并打个招呼。", false,
        new[] { WorkshopEvents.FocusCompleted }, Array.Empty<string>())
    {
        ApiVersion = WorkshopHost.TypedApiVersion
    };

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event)
    {
        if (@event.Name != WorkshopEvents.FocusCompleted) return Array.Empty<WorkshopCommand>();
        _completedModuloThree = (_completedModuloThree + 1) % 3;
        return _completedModuloThree == 0
            ? new[] { WorkshopFocusRewards.Celebrate(), WorkshopFocusRewards.ShowHello() }
            : Array.Empty<WorkshopCommand>();
    }
}
