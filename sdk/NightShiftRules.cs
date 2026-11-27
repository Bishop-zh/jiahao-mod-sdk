namespace Jiahao.ModSdk;

/// <summary>社区工作的报酬与补给规则副本。货币金额以十分之一单位计。</summary>
public readonly record struct NightShiftRules(
    string ModId,
    string SupplyName,
    int SupplyPriceTenths,
    int StartHourUtc,
    int EndHourUtc,
    int WinBonusTenths);

/// <summary>每个 DLL 提供一个公共的具体实现，并带有公共无参构造函数。</summary>
/// <remarks>受信任的本地代码拥有游戏进程权限。</remarks>
public interface INightShiftMod
{
    NightShiftRules GetNightShiftRules();
}
