using Jiahao.ModSdk;

namespace Jiahao.Example;

public sealed class AnimatedPetMod : IWorkshopMod
{
    public WorkshopModDefinition Describe() => new(
        "animated_pet", "动画桌宠", "切换作者动画和恢复原角色。", true,
        new[] { "mode_start", "mode_select", "host_result" }, new[] { "host", "pet", "images" })
    {
        Assets = new[]
        {
            new WorkshopAsset("idle", "AuthorPet.idle.png"),
            new WorkshopAsset("step", "AuthorPet.step.png")
        }
    };

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent ev)
    {
        if (ev.Name == "mode_start")
            return [
                new("mode_title", Value: "动画桌宠"),
                new("mode_text", Value: "正在读取作者动画…"),
                WorkshopHost.Request("register", "pet.register", new
                {
                    Id = "hero", Name = "作者桌宠",
                    Idle = new { Frames = new[] { "idle", "step" }, DurationsMs = new[] { 400, 400 } },
                    Actions = new[]
                    {
                        new { Id = "greet", Frames = new[] { "step", "idle", "step", "idle" }, DurationsMs = new[] { 100, 100, 100, 100 } },
                        new { Id = "turn", Frames = new[] { "idle", "step" }, DurationsMs = new[] { 600, 600 } }
                    }
                })
            ];
        if (WorkshopHost.TryReadResult(ev, out var result))
        {
            if (!result.Ok)
                return [new("mode_text", Value: $"动画操作失败（{result.Error}）")];
            return result.RequestId == "register"
                ? [WorkshopHost.Request("activate", "pet.activate", new { Id = "hero" })]
                : View();
        }
        if (ev.Name == "mode_select")
            return ev.Fields.GetValueOrDefault("choice_id") switch
            {
                "greet" or "turn" => [WorkshopHost.Request("play", "pet.play", new { Id = "hero", ActionId = ev.Fields["choice_id"] })],
                "restore" => [WorkshopHost.Request("restore", "pet.restore")],
                "activate" => [WorkshopHost.Request("activate", "pet.activate", new { Id = "hero" })],
                _ => []
            };
        return [];
    }

    private static WorkshopCommand[] View() =>
    [
        new("mode_text", Value: "作者桌宠有自己的循环待机和两个动作。关闭玩法会恢复原角色。"),
        new("mode_choice", "greet", "招呼"),
        new("mode_choice", "turn", "转身"),
        new("mode_choice", "restore", "恢复原角色"),
        new("mode_choice", "activate", "显示作者桌宠")
    ];
}
