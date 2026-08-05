using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Patches;

public static class HodMeltdownPatch
{
    private static readonly AccessTools.FieldRef<Creature, List<PowerModel>> _powersRef =
        AccessTools.FieldRefAccess<Creature, List<PowerModel>>("_powers");

    public static void ApplyDebuff(Creature creature, int amount)
    {
        if (amount <= 0) return;
        var powers = _powersRef(creature);

        ApplyPowerTo(powers, -amount, typeof(StrengthPower));
        ApplyPowerTo(powers, -amount, typeof(DexterityPower));

        SephirahMeltdownSpireEntry.Logger.Info(
            $"[SMS] Hod applied -{amount} Str / -{amount} Dex.");
    }

    private static void ApplyPowerTo(List<PowerModel> powers, int delta, Type powerType)
    {
        var existing = powers.Find(p => p.GetType() == powerType);
        if (existing != null)
        {
            Traverse.Create(existing).Property<int>("Amount").Value += delta;
        }
        else
        {
            var canonical = (PowerModel)Activator.CreateInstance(powerType)!;
            powers.Add(canonical.ToMutable(delta));
        }
    }
}
