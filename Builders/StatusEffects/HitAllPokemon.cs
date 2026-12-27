using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.Scriptables.TargetModes;
using Types = PokemonMod.Variables.Types;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class HitAllPokemon : IStatusBuilder
{
    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;

    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectChangeTargetMode>(Name)
            .WithText("Hits all Pokemon")
            .WithStackable(false)
            .WithCanBeBoosted(false)
            .SubscribeToAfterAllBuildEvent<StatusEffectChangeTargetMode>(status =>
            {
                status.targetMode = new Script<TargetModeAlliesAndEnemies>(t =>
                {
                    t.constraints =
                    [
                        TargetConstraintHelper.IsPokemon(),
                    ];
                });
            });
    }
}