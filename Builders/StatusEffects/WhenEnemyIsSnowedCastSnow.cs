using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Cards.FieldEffects;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.Keywords;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class WhenEnemyIsSnowedCastSnow : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectApplyXWhenYAppliedTo>(Name)
            .WithText($"When an enemy is <keyword=snow>'d, {Mod.KeywordTag(Cast.Name)} <{{a}}> {Mod.CardTag(Snowfall.Name)}")
            .WithStackable(true)
            .WithCanBeBoosted(true)
            .SubscribeToAfterAllBuildEvent<StatusEffectApplyXWhenYAppliedTo>(status =>
            {
                status.effectToApply = Mod.GetStatus(InstantCastSnowfall.Name);
                status.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
                status.whenAppliedTypes = [Mod.GetStatus("Snow").type];
                status.whenAppliedToFlags = StatusEffectApplyX.ApplyToFlags.Enemies;
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}