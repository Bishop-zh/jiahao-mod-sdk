using Jiahao.ModSdk;

namespace Jiahao.Example;

// Compiled separately from the game, referencing only the public SDK.
public sealed class NightShiftMod : INightShiftMod
{
    public NightShiftRules GetNightShiftRules() => new(
        ModId: "oddlemon.night-shift",
        SupplyName: "Night Shift Coffee",
        SupplyPriceTenths: 25,
        StartHourUtc: 22,
        EndHourUtc: 6,
        WinBonusTenths: 30);
}
