using MegaCrit.Sts2.Core.Runs;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Abstracts;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

/// <summary>
/// Yesod (The Information Department).
/// Card portraits are censored; card titles and descriptions are hidden.
/// </summary>
public class YesodMeltdownEffect : MeltdownEffectTemplate
{
    public static bool IsActive { get; set; }

    public YesodMeltdownEffect() : base("yesod") { }

    public override void Apply(RunState runState)
    {
        IsActive = true;
        SephirahMeltdownSpireEntry.Logger.Info(
            "[SMS] Yesod's Meltdown is now active. Card portraits will be censored, titles and descriptions hidden.");
    }

    public static void Deactivate() => IsActive = false;
}
