using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using UnityEngine;
using Types = PokemonMod.Variables.Types;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class OnCardPlayedIncreasePositiveStatusOfWaterFlyingElectric : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectApplyXOnCardPlayed>(Name)
            .WithText(
                $"Increase positive statuses of <sprite name={Types.Water.Keyword()}>, <sprite name={Types.Electric.Keyword()}>, and <sprite name={Types.Flying.Keyword()}> Pokemon by <{{a}}>")
            .WithStackable(true)
            .WithCanBeBoosted(true)
            .SubscribeToAfterAllBuildEvent<StatusEffectApplyXOnCardPlayed>(status =>
            {
                status.effectToApply = Mod.GetStatus(InstantCountUpPositiveStatuses.Name);
                status.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self | StatusEffectApplyX.ApplyToFlags.Allies | StatusEffectApplyX.ApplyToFlags.Enemies;

                status.applyConstraints =
                [
                    TargetConstraintHelper.HasStatus(Types.Water.Name),
                    TargetConstraintHelper.HasStatus(Types.Electric.Name),
                    TargetConstraintHelper.HasStatus(Types.Flying.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}