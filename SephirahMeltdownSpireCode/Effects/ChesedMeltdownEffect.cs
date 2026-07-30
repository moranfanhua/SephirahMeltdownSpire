using MegaCrit.Sts2.Core.Runs;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Abstracts;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

/// <summary>
/// Chesed (The Welfare Department).
/// Enemies have a 25% chance to deal 5x damage.
/// </summary>
public class ChesedMeltdownEffect : MeltdownEffectTemplate
{
    public static bool IsActive { get; set; }

    public ChesedMeltdownEffect() : base("chesed") { }

    public override void Apply(RunState runState)
    {
        IsActive = true;
        SephirahMeltdownSpireEntry.Logger.Info(
            "[SMS] Chesed's Meltdown is now active. 25% chance of 5x enemy damage.");
    }

    public static void Deactivate() => IsActive = false;
}
