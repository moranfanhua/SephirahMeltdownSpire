using MegaCrit.Sts2.Core.Runs;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Abstracts;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

/// <summary>
/// Tiphereth (The Central Command Department).
/// 5% chance on killing an enemy that a copy of that enemy spawns. Can recurse.
/// </summary>
public class TipherethMeltdownEffect : MeltdownEffectTemplate
{
    public static bool IsActive { get; set; }

    public TipherethMeltdownEffect() : base("tiphereth") { }

    public override void Apply(RunState runState)
    {
        IsActive = true;
        SephirahMeltdownSpireEntry.Logger.Info(
            "[SMS] Tiphereth's Meltdown is now active. 5% chance of enemy respawn on kill.");
    }

    public static void Deactivate() => IsActive = false;
}
