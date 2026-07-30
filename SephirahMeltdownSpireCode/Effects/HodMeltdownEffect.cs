using System.Linq;
using MegaCrit.Sts2.Core.Runs;
using STS2RitsuLib;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Abstracts;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Patches;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

/// <summary>
/// Hod (The Training Department).
/// At start of combat: lose 1 Str/1 Dex in Acts 1-2, lose 2 Str/2 Dex in Act 3+.
/// </summary>
public class HodMeltdownEffect : MeltdownEffectTemplate
{
    public static bool IsActive { get; set; }
    public static int ActIndex { get; set; }

    public HodMeltdownEffect() : base("hod") { }

    public override void Apply(RunState runState)
    {
        IsActive = true;
        ActIndex = runState.CurrentActIndex;
        RitsuLibFramework.SubscribeLifecycle<CombatStartingEvent>(OnCombatStarting);
        SephirahMeltdownSpireEntry.Logger.Info(
            $"[SMS] Hod's Meltdown is now active (Act {ActIndex + 1}: -{DebuffAmount} Str/Dex per combat start).");
    }

    public static void Deactivate() => IsActive = false;

    private static int DebuffAmount => ActIndex >= 2 ? 2 : 1;

    private static void OnCombatStarting(CombatStartingEvent evt)
    {
        if (!IsActive) return;

        var combatState = MegaCrit.Sts2.Core.Combat.CombatManager.Instance.DebugOnlyGetState();
        if (combatState == null) return;

        foreach (var player in combatState.Players)
        {
            var creature = player.Creature;
            if (creature == null) continue;
            HodMeltdownPatch.ApplyDebuff(creature, DebuffAmount);
        }
    }
}
