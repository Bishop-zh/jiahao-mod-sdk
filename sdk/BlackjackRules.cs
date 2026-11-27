namespace Jiahao.ModSdk;

/// <summary>规则快照的副本。每局开始时由游戏锁定。</summary>
public readonly record struct BlackjackRules(bool DealerHitsSoft17);

/// <summary>每个 DLL 提供一个公共的具体实现，并带有公共无参构造函数。</summary>
/// <remarks>受信任的本地代码拥有玩家的游戏进程权限。</remarks>
public interface IBlackjackRulesMod
{
    BlackjackRules GetBlackjackRules();
}
