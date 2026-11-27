using Jiahao.ModSdk;

namespace Jiahao.Example;

// Compiled separately from the game; no Godot or game implementation reference.
public sealed class Soft17Mod : IBlackjackRulesMod
{
    public BlackjackRules GetBlackjackRules() => new(DealerHitsSoft17: true);
}
