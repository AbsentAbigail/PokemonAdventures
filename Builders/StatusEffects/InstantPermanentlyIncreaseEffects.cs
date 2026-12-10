using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.StatusEffectImplementations;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class InstantPermanentlyIncreaseEffects : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectInstantPermanentlyIncreaseEffects>(Name)
            .WithText("Permanently increase a Pokemon's effects by <{a}>")
            .WithStackable(true)
            .WithCanBeBoosted(false)
            .SubscribeToAfterAllBuildEvent<StatusEffectInstantPermanentlyIncreaseEffects>(status =>
            {
                status.ongoingIncrease = Mod.GetStatus("Ongoing Increase Effects");
                status.targetConstraints =
                [
                    TargetConstraintHelper.General<TargetConstraintCanBeBoosted>(),
                    TargetConstraintHelper.IsPokemon(),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}