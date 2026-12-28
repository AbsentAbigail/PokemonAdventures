using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.Scriptables.CardScripts;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Upgrades;

[UsedImplicitly]
public class CardUpgradeDoubleShock : IUpgradeBuilder
{
    public DataFileBuilder<CardUpgradeData, CardUpgradeDataBuilder> Builder()
    {
        var type = Types.Electric;
        
        return new CardUpgradeDataBuilder(Mod.Instance)
            .Create(Name)
            .WithType(CardUpgradeData.Type.Charm)
            .WithImage(Mod.GetCharmSprite("DoubleShock"))
            .WithTitle("TM - Double Shock")
            .WithText($"""
                       Add <x1><keyword=frenzy>
                       <-2><keyword=health>
                       Lose {Mod.KeywordTag(type.Keyword())}
                       """)
            .InCharmPool()
            .SubscribeToAfterAllBuildEvent(charm =>
            {
                charm.hp = -2;
                charm.effects =
                [
                    Mod.SStack("MultiHit"),
                ];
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
                    TargetConstraintHelper.DoesTrigger(),
                    TargetConstraintHelper.HealthMoreThan(2),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}