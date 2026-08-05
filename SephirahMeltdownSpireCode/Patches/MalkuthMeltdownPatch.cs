using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Patches;

/// <summary>
/// Malkuth's Meltdown: when active, redirects manual card plays to a random card from hand.
/// </summary>
[HarmonyPatch(typeof(CardModel), nameof(CardModel.TryManualPlay))]
public static class MalkuthMeltdownPatch
{
    [ThreadStatic]
    private static bool _isRedirecting;

    [HarmonyPrefix]
    public static bool Prefix(CardModel __instance, Creature? target)
    {
        if (!MalkuthMeltdownEffect.IsActive || _isRedirecting)
            return true;

        var hand = __instance.Owner?.PlayerCombatState?.Hand?.Cards;
        if (hand == null || hand.Count <= 1)
            return true;

        var rng = new System.Random();
        var randomCard = hand[rng.Next(hand.Count)];

        if (randomCard == __instance)
            return true;

        _isRedirecting = true;
        try
        {
            SephirahMeltdownSpireEntry.Logger.Info(
                $"[SMS] Malkuth redirected: {__instance.Id.Entry} -> {randomCard.Id.Entry}");
            randomCard.TryManualPlay(target);
        }
        finally
        {
            _isRedirecting = false;
        }

        return false;
    }
}
