using Jiahao.ModSdk;

namespace Jiahao.Example;

/// <summary>Replaces local dealer policy, adjusts local payouts and decorates author bubbles.</summary>
public sealed class MethodPatchesMod : IWorkshopMod, IWorkshopMethodPatches
{
    public WorkshopModDefinition Describe() => new(
        "method_patches", "Community method patches", "Local Blackjack and author bubble patches", false,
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
                return WorkshopMethodOutcome.Set(new { Text = "[Community] " + context.Result.GetProperty("text").GetString() });
            default:
                return WorkshopMethodOutcome.Pass;
        }
    }
}
