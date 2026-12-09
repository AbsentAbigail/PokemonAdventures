using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.StatusEffectImplementations;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class WhenDebuffedApplyEqualSleep : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectApplyXWhenDebuffed>(Name)
            .WithText($"When debuffed, apply equal {Mod.KeywordTag(Keywords.Sleep.Name)} to the attacker")
            .WithStackable(false)
            .WithCanBeBoosted(false)
            .SubscribeToAfterAllBuildEvent<StatusEffectApplyXWhenDebuffed>(status =>
            {
                status.effectToApply = Mod.GetStatus(Sleep.Name);
                status.applyToFlags = StatusEffectApplyX.ApplyToFlags.Attacker;
                status.applyEqualAmount = true;
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}