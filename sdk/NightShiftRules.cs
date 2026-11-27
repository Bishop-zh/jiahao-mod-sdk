namespace Jiahao.ModSdk;

/// <summary>Copied community-only work and supply rules; currency amounts are tenths.</summary>
public readonly record struct NightShiftRules(
    string ModId,
    string SupplyName,
    int SupplyPriceTenths,
    int StartHourUtc,
    int EndHourUtc,
    int WinBonusTenths);

/// <summary>One public, concrete implementation with a public parameterless constructor per DLL.</summary>
/// <remarks>Trusted local code runs with process privileges. This interface is not a sandbox.</remarks>
public interface INightShiftMod
{
    NightShiftRules GetNightShiftRules();
}
