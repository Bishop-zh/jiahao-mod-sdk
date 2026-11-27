namespace Jiahao.ModSdk;

/// <summary>A copied rule snapshot. The game freezes it when a round begins.</summary>
public readonly record struct BlackjackRules(bool DealerHitsSoft17);

/// <summary>One public, concrete implementation with a public parameterless constructor per DLL.</summary>
/// <remarks>Trusted local code runs with the player's process privileges. This is not a sandbox.</remarks>
public interface IBlackjackRulesMod
{
    BlackjackRules GetBlackjackRules();
}
