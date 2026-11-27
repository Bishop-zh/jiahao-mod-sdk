using Jiahao.ModSdk;

namespace Jiahao.Example;

// 独立于游戏编译，仅引用公开 SDK。
public sealed class NightShiftMod : INightShiftMod
{
    public NightShiftRules GetNightShiftRules() => new(
        ModId: "oddlemon.night-shift",
        SupplyName: "夜班咖啡",
        SupplyPriceTenths: 25,
        StartHourUtc: 22,
        EndHourUtc: 6,
        WinBonusTenths: 30);
}
