using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Patches;

/// <summary>
/// Netzach's Meltdown: disables campfire options when active.
/// </summary>
[HarmonyPatch(typeof(RestSiteOption), nameof(RestSiteOption.Generate))]
public static class NetzachDisableRestSitePatch
{
    [HarmonyPostfix]
    public static void Postfix(Player player, ref List<RestSiteOption> __result)
    {
        if (!NetzachMeltdownEffect.IsActive) return;
        __result.Clear();
    }
}
