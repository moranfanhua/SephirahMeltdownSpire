using System.Linq;
using MegaCrit.Sts2.Core.Runs;
using STS2RitsuLib;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Abstracts;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;

/// <summary>
/// Netzach (The Safety Department).
/// Campfires are disabled. Instead, every 5 combats a random card is upgraded
/// and the player heals 15% of their max HP.
/// </summary>
public class NetzachMeltdownEffect : MeltdownEffectTemplate
{
    public static bool IsActive { get; set; }
    public static int CombatCount { get; set; }

    public NetzachMeltdownEffect() : base("netzach") { }

    public override void Apply(RunState runState)
    {
        IsActive = true;
        CombatCount = 0;
        RitsuLibFramework.SubscribeLifecycle<CombatEndedEvent>(OnCombatEnded);
        SephirahMeltdownSpireEntry.Logger.Info(
            "[SMS] Netzach's Meltdown is now active. Campfires disabled; every 5th combat upgrades a card and heals.");
    }

    public static void Deactivate() => IsActive = false;

    private static void OnCombatEnded(CombatEndedEvent evt)
    {
        if (!IsActive) return;

        CombatCount++;
        if (CombatCount % 5 != 0) return;

        var player = evt.RunState.Players.FirstOrDefault();
        if (player == null) return;

        var upgradable = player.Deck.Cards.Where(c => c.IsUpgradable).ToList();
        if (upgradable.Count > 0)
        {
            var rng = new System.Random();
            var card = upgradable[rng.Next(upgradable.Count)];
            MegaCrit.Sts2.Core.Commands.CardCmd.Upgrade(card);
            SephirahMeltdownSpireEntry.Logger.Info(
                $"[SMS] Netzach upgraded: {card.Id.Entry}");
        }

        var healAmount = player.Creature.MaxHp * 0.15m;
        _ = MegaCrit.Sts2.Core.Commands.CreatureCmd.Heal(player.Creature, healAmount);
        SephirahMeltdownSpireEntry.Logger.Info(
            $"[SMS] Netzach healed player for {healAmount:F0} HP (combat #{CombatCount}).");
    }
}
