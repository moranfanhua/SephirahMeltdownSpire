using MegaCrit.Sts2.Core.Runs;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Abstracts;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

/// <summary>
/// Binah (The Extraction Department).
/// Effect: TODO — Placeholder.
/// </summary>
public class BinahMeltdownEffect : MeltdownEffectTemplate
{
    public BinahMeltdownEffect() : base("binah") { }

    public override void Apply(RunState runState)
    {
        // TODO: Implement Binah's meltdown effect.
        SephirahMeltdownSpireEntry.Logger.Info("[SMS] BinahMeltdownEffect applied (stub).");
    }
}
