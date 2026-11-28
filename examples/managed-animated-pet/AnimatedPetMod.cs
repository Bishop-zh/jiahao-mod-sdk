using Jiahao.ModSdk;

namespace Jiahao.Example;

public sealed class AnimatedPetMod : IWorkshopMod
{
    public WorkshopModDefinition Describe() => new(
        "animated_pet", "动画桌宠", "切换作者动画和恢复原角色。", true,
        new[] { WorkshopEvents.ModeStart, WorkshopEvents.ModeSelect, WorkshopEvents.HostResult }, new[] { WorkshopCapabilities.Host, WorkshopCapabilities.Pet, WorkshopCapabilities.Images })
    {
        ApiVersion = WorkshopHost.TypedApiVersion,
        Assets = new[]
        {
            new WorkshopAsset("idle", "AuthorPet.idle.png"),
            new WorkshopAsset("step", "AuthorPet.step.png")
        }
    };

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent ev)
    {
        if (ev.Name == WorkshopEvents.ModeStart)
            return [
                WorkshopMode.SetTitle("动画桌宠"),
                WorkshopMode.SetText("正在读取作者动画…"),
                WorkshopPets.Register("register", "hero", "作者桌宠",
                    idle: new WorkshopPetAnimation(new[] { "idle", "step" }, new[] { 400, 400 }),
                    actions: new[]
                    {
                        new WorkshopPetAction("greet", new[] { "step", "idle", "step", "idle" },
                            new[] { 100, 100, 100, 100 }),
                        new WorkshopPetAction("turn", new[] { "idle", "step" }, new[] { 600, 600 })
                    })
            ];
        if (WorkshopHost.TryReadResult(ev, out var result))
        {
            if (!result.Ok)
                return [WorkshopMode.SetText($"动画操作失败（{result.Error}）")];
            return result.RequestId == "register"
                ? [WorkshopPets.Activate("activate", "hero")]
                : View();
        }
        if (ev.Name == WorkshopEvents.ModeSelect)
            return ev.Fields.GetValueOrDefault("choice_id") switch
            {
                "greet" or "turn" => [WorkshopPets.Play("play", "hero", ev.Fields["choice_id"])],
                "restore" => [WorkshopPets.Restore("restore")],
                "activate" => [WorkshopPets.Activate("activate", "hero")],
                _ => []
            };
        return [];
    }

    private static WorkshopCommand[] View() =>
    [
        WorkshopMode.SetText("作者桌宠有自己的循环待机和两个动作。关闭玩法会恢复原角色。"),
        WorkshopMode.AddChoice("greet", "招呼"),
        WorkshopMode.AddChoice("turn", "转身"),
        WorkshopMode.AddChoice("restore", "恢复原角色"),
        WorkshopMode.AddChoice("activate", "显示作者桌宠")
    ];
}
