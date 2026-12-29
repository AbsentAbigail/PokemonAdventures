using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Cards.FieldEffects;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.Keywords;
using PokemonMod.Helpers;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class WhenSnowfallDestroyedCastSnowfall : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectApplyXWhenCardDestroyed>(Name)
            .WithText($"When {Mod.CardTag(Snowfall.Name)} is destroyed, {Mod.KeywordTag(Cast.Name)} <{{a}}> {Mod.CardTag(Snowfall.Name)}")
            .WithStackable(true)
            .WithCanBeBoosted(true)
            .SubscribeToAfterAllBuildEvent<StatusEffectApplyXWhenCardDestroyed>(status =>
            {
                status.effectToApply = Mod.GetStatus(CastSnowfall.Name);
                status.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
                status.mustBeOnBoard = false;
                status.constraints =
                [
                    TargetConstraintHelper.General<TargetConstraintIsSpecificCard>("Is Snowfall",
                        script => script.allowedCards = [Mod.GetCard(Snowfall.Name)]),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}