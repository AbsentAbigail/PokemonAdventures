using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class WhenCardDestroyedApplyParalysisToPokemon : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectApplyXWhenCardDestroyed>(Name)
            .WithText($"When a card is destroyed, apply <{{a}}>{Mod.KeywordTag(Keywords.Paralysis.Name)} to all Pokemon")
            .WithStackable(true)
            .WithCanBeBoosted(true)
            .SubscribeToAfterAllBuildEvent<StatusEffectApplyXWhenCardDestroyed>(status =>
            {
                status.effectToApply = Mod.GetStatus(Paralysis.Name);
                status.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self 
                                      | StatusEffectApplyX.ApplyToFlags.Allies | StatusEffectApplyX.ApplyToFlags.Enemies;
                status.mustBeOnBoard = false;
                status.applyConstraints =
                [
                    TargetConstraintHelper.IsPokemon(),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}