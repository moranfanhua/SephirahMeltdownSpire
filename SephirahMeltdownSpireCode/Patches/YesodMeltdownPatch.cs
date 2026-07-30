using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Patches;

/// <summary>Yesod: Replaces the card portrait with a censored image.</summary>
[HarmonyPatch(typeof(CardModel), nameof(CardModel.PortraitPath), MethodType.Getter)]
public static class YesodCensorPortraitPatch
{
    private const string CensoredPath = "res://SephirahMeltdownSpire/Images/censored_portrait.png";

    [HarmonyPrefix]
    public static bool Prefix(ref string __result)
    {
        if (!YesodMeltdownEffect.IsActive)
            return true;
        __result = CensoredPath;
        return false;
    }
}

/// <summary>Yesod: Hides the card title (returns empty string).</summary>
[HarmonyPatch(typeof(CardModel), nameof(CardModel.Title), MethodType.Getter)]
public static class YesodCensorTitlePatch
{
    [HarmonyPrefix]
    public static bool Prefix(ref string __result)
    {
        if (!YesodMeltdownEffect.IsActive)
            return true;
        __result = "";
        return false;
    }
}

/// <summary>Yesod: Hides the card description.</summary>
[HarmonyPatch(typeof(CardModel), nameof(CardModel.Description), MethodType.Getter)]
public static class YesodCensorDescriptionPatch
{
    [HarmonyPrefix]
    public static bool Prefix(ref LocString __result)
    {
        if (!YesodMeltdownEffect.IsActive)
            return true;
        __result = new LocString("meltdown_effects", "yesod.censored");
        return false;
    }
}
