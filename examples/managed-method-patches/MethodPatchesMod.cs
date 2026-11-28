using Jiahao.ModSdk;

namespace Jiahao.Example;

/// <summary>替换本地庄家策略、调整本地结算，并为作者气泡添加文字。</summary>
public sealed class MethodPatchesMod : IWorkshopMod, IWorkshopMethodPatches
{
    public WorkshopModDefinition Describe() => new(
        "method_patches", "社区方法补丁", "修改本地二十一点规则和作者气泡。", false,
        Array.Empty<string>(), new[] { WorkshopCapabilities.Patches })
    {
        ApiVersion = WorkshopHost.TypedApiVersion
    };

    public IReadOnlyList<WorkshopCommand> OnEvent(WorkshopEvent @event) => Array.Empty<WorkshopCommand>();

    public IReadOnlyList<WorkshopMethodPatch> DescribeMethodPatches() => new[]
    {
        WorkshopDealerDecisionPatch.Declare(WorkshopMethodStage.Replace),
        WorkshopHandPayoutPatch.Declare(WorkshopMethodStage.After),
        WorkshopBubbleTextPatch.Declare(WorkshopMethodStage.After)
    };

    public WorkshopMethodOutcome PatchMethod(WorkshopMethodContext context)
    {
        if (WorkshopDealerDecisionPatch.TryReadArguments(context, out var dealer))
            return WorkshopDealerDecisionPatch.SetResult(dealer.Total < 18);

        if (WorkshopHandPayoutPatch.TryReadArguments(context, out var hand)
            && hand.Outcome is WorkshopPayoutOutcome.Win or WorkshopPayoutOutcome.Blackjack
            && WorkshopHandPayoutPatch.TryReadResult(context, out var payout))
        {
            // 派彩超过宿主整数上限时，保留已有结果。
            return payout <= int.MaxValue - 10
                ? WorkshopHandPayoutPatch.SetResult(payout + 10)
                : WorkshopMethodOutcome.Pass;
        }

        if (WorkshopBubbleTextPatch.TryReadResult(context, out var text))
            return WorkshopBubbleTextPatch.SetResult("[Community] " + text);

        return WorkshopMethodOutcome.Pass;
    }
}
