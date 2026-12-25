using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.StatusEffectImplementations;
using Types = PokemonMod.Variables.Types;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class WhenHitByElectricOrWaterGainHealthInstead : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectWhenHitRestoreHealthInstead>(Name)
            .WithText($"When hit by a <sprite name={Types.Water.Keyword()}> or <sprite name={Types.Electric.Keyword()}> Pokemon, restore equal <keyword=health> instead")
            .WithStackable(false)
            .WithCanBeBoosted(false)
            .SubscribeToAfterAllBuildEvent<StatusEffectWhenHitRestoreHealthInstead>(status =>
            {
                status.effectToApply = Mod.GetStatus("Increase Max Health");
                status.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
                status.applyEqualAmount = true;
                
                status.attackerConstraint =
                [
                    TargetConstraintHelper.IsOfTypes([
                            Types.Water.Name,
                            Types.Electric.Name,
                        ]),
                ];
            });
    }
    
    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}