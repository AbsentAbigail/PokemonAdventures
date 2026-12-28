using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Upgrades;

[UsedImplicitly]
public class CardUpgradeTrickOrTreat : IUpgradeBuilder
{
    public DataFileBuilder<CardUpgradeData, CardUpgradeDataBuilder> Builder()
    {
        var type = Types.Ghost;
        
        return new CardUpgradeDataBuilder(Mod.Instance)
            .Create(Name)
            .WithType(CardUpgradeData.Type.Charm)
            .WithImage(Mod.GetCharmSprite("TrickOrTreat"))
            .WithTitle("TM - Trick-or-Treat")
            .WithText($"Gain {Mod.KeywordTag(type.Keyword())}")
            .InCharmPool()
            .SubscribeToAfterAllBuildEvent(charm =>
            {
                charm.effects = [Mod.SStack(type.Name)];
                charm.targetConstraints =
                [
                    TargetConstraintHelper.IsOfTypes([type.Name], not: true),
                    TargetConstraintHelper.IsPokemon(),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}