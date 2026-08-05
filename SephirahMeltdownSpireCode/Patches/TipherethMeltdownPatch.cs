using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Patches;

/// <summary>
/// Tiphereth's Meltdown: 5% chance to spawn a clone of a killed enemy.
/// </summary>
[HarmonyPatch(typeof(CombatState), nameof(CombatState.RemoveCreature))]
public static class TipherethMeltdownPatch
{
    /// <summary>Recursion depth guard — prevents chains deeper than 5.</summary>
    [ThreadStatic]
    private static int _recursionDepth;

    /// <summary>Maximum allowed recursion depth for respawn chains.</summary>
    private const int MaxRecursionDepth = 5;

    private const double SpawnChance = 0.05;

    [HarmonyPostfix]
    public static void Postfix(CombatState __instance, Creature creature)
    {
        if (!TipherethMeltdownEffect.IsActive) return;
        if (_recursionDepth >= MaxRecursionDepth) return;

        // Only trigger for dead monsters, not escaping creatures or players
        if (!creature.IsDead || !creature.IsMonster || creature.Monster == null) return;

        var rng = new System.Random();
        if (rng.NextDouble() >= SpawnChance) return;

        _recursionDepth++;
        try
        {
            var clone = creature.Monster.ToMutable();
            var newCreature = __instance.CreateCreature(clone, creature.Side, creature.SlotName);
            __instance.AddCreature(newCreature);

            SephirahMeltdownSpireEntry.Logger.Info(
                $"[SMS] Tiphereth respawned: {creature.Monster.Id.Entry} (depth {_recursionDepth}).");
        }
        finally
        {
            _recursionDepth--;
        }
    }
}
