using MegaCrit.Sts2.Core.Runs;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Abstracts;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

/// <summary>
/// Malkuth (The Control Department).
/// When the player plays a card, a random card from hand is played instead.
/// </summary>
public class MalkuthMeltdownEffect : MeltdownEffectTemplate
{
    public static bool IsActive { get; set; }

    public MalkuthMeltdownEffect() : base("malkuth") { }

    public override void Apply(RunState runState)
    {
        IsActive = true;
        SephirahMeltdownSpireEntry.Logger.Info(
            "[SMS] Malkuth's Meltdown is now active. Card plays will be randomly redirected.");
    }

    public static void Deactivate() => IsActive = false;
}
