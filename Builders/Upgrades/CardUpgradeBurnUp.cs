using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.Scriptables.CardScripts;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Upgrades;

[UsedImplicitly]
public class CardUpgradeBurnUp : IUpgradeBuilder
{
    public DataFileBuilder<CardUpgradeData, CardUpgradeDataBuilder> Builder()
    {
        var type = Types.Fire;
        
        return new CardUpgradeDataBuilder(Mod.Instance)
            .Create(Name)
            .WithType(CardUpgradeData.Type.Charm)
            .WithImage(Mod.GetCharmSprite("BurnUp"))
            .WithTitle("TM - Burn Up")
            .WithText($"""
                       <+2><keyword=attack>
                       Lose {Mod.KeywordTag(type.Keyword())}
                       """)
            .InCharmPool()
            .SubscribeToAfterAllBuildEvent(charm =>
            {
                charm.damage = 2;
                charm.scripts =
                [
                    new Script<CardScriptRemoveType>($"Remove {type.ReadableName()} Type",script =>
                    {
                        script.typesToRemove = [type.Keyword()];
                    }),
                ];
                charm.targetConstraints =
                [
                    TargetConstraintHelper.IsOfTypes([type.Name]),
                    TargetConstraintHelper.General<TargetConstraintDoesAttack>(),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}