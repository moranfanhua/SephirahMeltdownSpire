using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Patches;

/// <summary>
/// Hokma's Meltdown: auto-ends the player turn after a time limit.
/// </summary>
[HarmonyPatch(typeof(CombatManager), nameof(CombatManager.StartTurn))]
public static class HokmaMeltdownPatch
{
    /// <summary>Accessor for <see cref="CombatManager._state"/> private field.</summary>
    private static readonly AccessTools.FieldRef<CombatManager, CombatState?> StateRef =
        AccessTools.FieldRefAccess<CombatManager, CombatState?>("_state");

    [HarmonyPostfix]
    public static void Postfix(CombatManager __instance)
    {
        if (!HokmaMeltdownEffect.IsActive) return;

        var state = StateRef(__instance);
        if (state == null) return;

        // Only start timer for local players
        var players = state.Players;
        if (players.Count == 0) return;

        int seconds = HokmaMeltdownEffect.TimerSeconds;

        foreach (var player in players)
        {
            Task.Run(async () =>
            {
                await Task.Delay(seconds * 1000);
                if (!HokmaMeltdownEffect.IsActive) return;

                SephirahMeltdownSpireEntry.Logger.Info(
                    $"[SMS] Hokma: {seconds}s elapsed, forcing end of turn.");
                __instance.SetReadyToEndTurn(player, false);
            });
        }
    }
}
