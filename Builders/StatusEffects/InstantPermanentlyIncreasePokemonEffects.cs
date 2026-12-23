using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.StatusEffectImplementations;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class InstantPermanentlyIncreasePokemonEffects : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectInstantPermanentlyAddEffect>(Name)
            .WithText("Permanently increase a Pokemon's effects by <{a}>\nCan be used once per Pokemon")
            .WithStackable(true)
            .WithCanBeBoosted(false)
            .SubscribeToAfterAllBuildEvent<StatusEffectInstantPermanentlyAddEffect>(status =>
            {
                status.ongoingIncrease = Mod.GetStatus("Ongoing Increase Effects");
                status.targetConstraints =
                [
                    TargetConstraintHelper.General<TargetConstraintCanBeBoosted>(),
                    TargetConstraintHelper.IsPokemon(),
                    TargetConstraintHelper.CustomData(Name, data => data is > 0, true),
                ];
                status.key = Name;
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}