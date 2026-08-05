using System;
using System.Linq;
using MegaCrit.Sts2.Core.Runs;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Abstracts;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Managers;

/// <summary>
/// Manages the random selection and triggering of Sephirah meltdown effects at run start.
/// From the pool of 9 available effects, a configurable number (ActiveEffectCount) are
/// randomly selected and applied.
/// </summary>
public static class MeltdownEffectManager
{
    public static int ActiveEffectCount { get; set; } = 3;

    private static readonly MeltdownEffectTemplate[] AllEffects =
    {
        new MalkuthMeltdownEffect(),
        new YesodMeltdownEffect(),
        new HodMeltdownEffect(),
        new NetzachMeltdownEffect(),
        new TipherethMeltdownEffect(),
        //new GeburaMeltdownEffect(),
        new ChesedMeltdownEffect(),
        //new BinahMeltdownEffect(),
        new HokmaMeltdownEffect(),
    };

    public static void TriggerRandomEffects(RunState runState)
    {
        var count = Math.Clamp(ActiveEffectCount, 1, AllEffects.Length);
        var rng = new Random();

        var selected = AllEffects
            .OrderBy(_ => rng.Next())
            .Take(count)
            .ToList();

        SephirahMeltdownSpireEntry.Logger.Info(
            $"[SMS] Activating {count} out of {AllEffects.Length} meltdown effects:");

        foreach (var effect in selected)
        {
            SephirahMeltdownSpireEntry.Logger.Info(
                $"  - {effect.Name}: {effect.Description}");
            effect.Apply(runState);
        }
    }
}
