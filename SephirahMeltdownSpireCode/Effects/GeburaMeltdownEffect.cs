using MegaCrit.Sts2.Core.Runs;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Abstracts;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

/// <summary>
/// Gebura (The Disciplinary Department).
/// Effect: TODO — Placeholder.
/// </summary>
public class GeburaMeltdownEffect : MeltdownEffectTemplate
{
    public GeburaMeltdownEffect() : base("gebura") { }

    public override void Apply(RunState runState)
    {
        // TODO: Implement Gebura's meltdown effect.
        SephirahMeltdownSpireEntry.Logger.Info("[SMS] GeburaMeltdownEffect applied (stub).");
    }
}
