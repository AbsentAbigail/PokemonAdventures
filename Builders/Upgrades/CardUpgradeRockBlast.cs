using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;

namespace PokemonMod.Builders.Upgrades;

[UsedImplicitly]
public class CardUpgradeRockBlast : IUpgradeBuilder
{
    public DataFileBuilder<CardUpgradeData, CardUpgradeDataBuilder> Builder()
    {
        return new CardUpgradeDataBuilder(Mod.Instance)
            .Create(Name)
            .WithType(CardUpgradeData.Type.Charm)
            .WithImage(Mod.GetCharmSprite("RockBlast"))
            .WithTitle("TM54 - Rock Blast")
            .WithText("""
                      <+2><keyword=counter>
                      While <keyword=shell>'d, gain <x2><keyword=frenzy>
                      """)
            .InCharmPool()
            .SubscribeToAfterAllBuildEvent(charm =>
            {
                charm.counter = 2;
                charm.effects =
                [
                    Mod.SStack(WhileShelledGainFrenzy.Name, 2),
                ];
                charm.targetConstraints =
                [
                    TargetConstraintHelper.ApplyCharmConstraint(),
                    TargetConstraintHelper.MaxCounterMoreThan(2),
                    TargetConstraintHelper.General<TargetConstraintCanBeHit>(),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}