using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.StatusEffectImplementations;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class InstantPermanentlyIncreaseHealth : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectInstantPermanentlyIncreaseStat>(Name)
            .WithText("Permanently increase a Pokemon's <keyword=health> by <{a}>\nCan be used once per Pokemon")
            .WithStackable(true)
            .WithCanBeBoosted(false)
            .SubscribeToAfterAllBuildEvent<StatusEffectInstantPermanentlyIncreaseStat>(status =>
            {
                status.health = true;
                status.targetConstraints =
                [
                    TargetConstraintHelper.HealthMoreThan(0),
                    TargetConstraintHelper.IsPokemon(),
                    TargetConstraintHelper.CustomData(Name, data => data is > 0, true),
                ];
                status.key = Name;
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}