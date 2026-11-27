using Jiahao.ModSdk;

namespace Jiahao.Example;

// 独立于游戏编译，仅引用公开 SDK。
public sealed class Soft17Mod : IBlackjackRulesMod
{
    public BlackjackRules GetBlackjackRules() => new(DealerHitsSoft17: true);
}
