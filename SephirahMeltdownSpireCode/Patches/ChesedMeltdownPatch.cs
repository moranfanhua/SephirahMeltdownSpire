using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Patches;

/// <summary>
/// Chesed's Meltdown: 25% chance that enemy damage is multiplied by 5.
/// Hooks into <see cref="Hook.ModifyDamage"/> before modifiers are applied.
/// </summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyDamage))]
public static class ChesedMeltdownPatch
{
    [HarmonyPrefix]
    public static void Prefix(ref decimal damage, Creature? dealer)
    {
        if (!ChesedMeltdownEffect.IsActive) return;
        if (dealer == null || !dealer.IsMonster) return;
        if (damage <= 0) return;

        if (new System.Random().NextDouble() < 0.25)
        {
            damage *= 5;
            SephirahMeltdownSpireEntry.Logger.Info(
                $"[SMS] Chesed: {dealer.Monster!.Id.Entry} x5 damage ({damage / 5} → {damage})!");
        }
    }
}
