using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.StatusEffectImplementations;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class WhenDrawnDealDamageToRandomBurnedEnemy : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectApplyXWhenDrawn>(Name)
            .WithText($"When drawn, deal <{{a}}> damage to a random {Mod.KeywordTag(Keywords.Burn.Name)}'d enemy")
            .WithStackable(true)
            .WithCanBeBoosted(true)
            .SubscribeToAfterAllBuildEvent<StatusEffectApplyXWhenDrawn>(status =>
            {
                status.doesDamage = true;
                status.dealDamage = true;
                status.countsAsHit = true;
                
                status.applyToFlags = StatusEffectApplyX.ApplyToFlags.RandomEnemy;
                status.applyConstraints =
                [
                    TargetConstraintHelper.HasStatus(Burn.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}