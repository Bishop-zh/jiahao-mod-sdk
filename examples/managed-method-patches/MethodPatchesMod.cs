using Jiahao.ModSdk;

namespace Jiahao.Example;

/// <summary>替换本地庄家策略、调整本地结算，并为作者气泡添加文字。</summary>
public sealed class MethodPatchesMod : IWorkshopMod, IWorkshopMethodPatches
{
    public WorkshopModDefinition Describe() => new(
        "method_patches", "社区方法补丁", "修改本地二十一点规则和作者气泡。", false,
        Array.Empty<string>(), new[] { "patches" });

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event) => Array.Empty<WorkshopCommand>();

    public IReadOnlyList<WorkshopMethodPatch> DescribeMethodPatches() => new[]
    {
        new WorkshopMethodPatch("blackjack.dealer_should_hit.v1", WorkshopMethodStage.Replace),
        new WorkshopMethodPatch("blackjack.hand_payout.v1", WorkshopMethodStage.After),
        new WorkshopMethodPatch("workshop.bubble_text.v1", WorkshopMethodStage.After)
    };

    public WorkshopMethodOutcome PatchMethod(WorkshopMethodContext context)
    {
        switch (context.Method)
        {
            case "blackjack.dealer_should_hit.v1":
                return WorkshopMethodOutcome.Set(new { Value = context.Arguments.GetProperty("total").GetDouble() < 18 });
            case "blackjack.hand_payout.v1" when context.Arguments.GetProperty("outcome").GetString() is "win" or "blackjack":
                return WorkshopMethodOutcome.Set(new { Value = context.Result.GetProperty("value").GetDouble() + 10 });
            case "workshop.bubble_text.v1":
                return WorkshopMethodOutcome.Set(new { Text = "【社区】" + context.Result.GetProperty("text").GetString() });
            default:
                return WorkshopMethodOutcome.Pass;
        }
    }
}
