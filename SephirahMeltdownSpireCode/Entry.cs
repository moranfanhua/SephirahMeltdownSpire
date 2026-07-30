using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib;
using STS2RitsuLib.Interop;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Effects;
using SephirahMeltdownSpire.SephirahMeltdownSpireCode.Managers;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode;

[ModInitializer(nameof(Initialize))]
public static class SephirahMeltdownSpireEntry
{
    public const string ModId = "SephirahMeltdownSpire";
    public static readonly Logger Logger = RitsuLibFramework.CreateLogger(ModId);

    public static void Initialize()
    {
        var assembly = Assembly.GetExecutingAssembly();
        
        ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly);

        // Register all Harmony patches
        new Harmony(ModId).PatchAll(assembly);

        // Subscribe to lifecycle events
        RitsuLibFramework.SubscribeLifecycle<RunStartedEvent>(OnRunStarted);
        RitsuLibFramework.SubscribeLifecycle<RunEndedEvent>(OnRunEnded);

        Logger.Info($"[{ModId}] Initialized. Awaiting run start...");
    }

    private static void OnRunStarted(RunStartedEvent evt)
    {
        Logger.Info($"[{ModId}] Run started. Rolling meltdown effects...");
        MeltdownEffectManager.TriggerRandomEffects(evt.RunState);
    }

    private static void OnRunEnded(RunEndedEvent evt)
    {
        Logger.Info($"[{ModId}] Run ended. Deactivating all meltdown effects...");
        MalkuthMeltdownEffect.Deactivate();
        YesodMeltdownEffect.Deactivate();
        NetzachMeltdownEffect.Deactivate();
        HodMeltdownEffect.Deactivate();
        TipherethMeltdownEffect.Deactivate();
        ChesedMeltdownEffect.Deactivate();
        HokmaMeltdownEffect.Deactivate();
    }
}
