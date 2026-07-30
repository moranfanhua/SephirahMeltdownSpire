using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Runs;

namespace SephirahMeltdownSpire.SephirahMeltdownSpireCode.Abstracts;

/// <summary>
/// Abstract base for all Sephirah meltdown effects.
/// Provides localization-aware Name and Description via <see cref="LocString"/>,
/// following the same pattern as ModCardTemplate / ModPowerTemplate.
///
/// Derived classes only need to:
/// 1. Call base(locKey) — the locKey maps to "meltdown_effects.{locKey}.name/desc"
/// 2. Override <see cref="Apply"/> with the actual effect logic.
/// </summary>
public abstract class MeltdownEffectTemplate
{
    /// <summary>The localization key used to resolve Name and Description.</summary>
    protected string LocKey { get; }

    /// <summary>The localization table for meltdown effects.</summary>
    private const string LocTable = "meltdown_effects";

    /// <summary>The display name of this meltdown effect.</summary>
    public virtual string Name => new LocString(LocTable, $"{LocKey}.name").GetFormattedText();

    /// <summary>A brief description of what this effect does.</summary>
    public virtual string Description => new LocString(LocTable, $"{LocKey}.desc").GetFormattedText();

    protected MeltdownEffectTemplate(string locKey)
    {
        LocKey = locKey;
    }

    /// <summary>
    /// Apply this effect to the current run.
    /// Called once at the start of the run, after all effects have been randomly selected.
    /// </summary>
    /// <param name="runState">The current run state.</param>
    public abstract void Apply(RunState runState);
}
