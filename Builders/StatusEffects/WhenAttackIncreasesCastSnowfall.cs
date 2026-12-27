using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Cards.FieldEffects;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.Keywords;
using PokemonMod.StatusEffectImplementations;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class WhenAttackIncreasesCastSnowfall : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectApplyXWhenAttackIncreases>(Name)
            .WithText($"When <keyword=attack> increases,{Mod.KeywordTag(Cast.Name)} <{{a}}> {Mod.CardTag(Snowfall.Name)}")
            .WithStackable(true)
            .WithCanBeBoosted(true)
            .SubscribeToAfterAllBuildEvent<StatusEffectApplyXWhenAttackIncreases>(status =>
            {
                status.effectToApply = Mod.GetStatus(InstantCastSnowfall.Name);
                status.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}