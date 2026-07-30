using MegaCrit.Sts2.Core.Runs;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Abstracts;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

/// <summary>
/// Hokma (The Records Department).
/// The turn auto-ends after a time limit: 40s in Acts 1-2, 20s in Act 3+.
/// </summary>
public class HokmaMeltdownEffect : MeltdownEffectTemplate
{
    public static bool IsActive { get; set; }
    public static int ActIndex { get; private set; }

    public HokmaMeltdownEffect() : base("hokma") { }

    public override void Apply(RunState runState)
    {
        IsActive = true;
        ActIndex = runState.CurrentActIndex;
        SephirahMeltdownSpireEntry.Logger.Info(
            $"[SMS] Hokma's Meltdown is now active ({TimerSeconds}s auto-end turn, Act {ActIndex + 1}).");
    }

    public static void Deactivate() => IsActive = false;

    public static int TimerSeconds => ActIndex >= 2 ? 20 : 40;
}
