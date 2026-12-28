using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Builders.Upgrades;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Enemies;

[UsedImplicitly]
public class TrainerInver : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Psychic Inver")
            .WithCardType("Miniboss")
            .SetStats(60, null, 0)
            .DropsBling(15)
            .SetSprites(
                Mod.GetSprite("Inver"),
                Mod.GetBackgroundSprite(BackgroundSprites.IlexForest))
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(WhileActiveInvertTypes.Name),
                ];
                card.traits =
                [
                    Mod.TStack("Backline"),
                ];
            })
            .WithBossRewards([
                Mod.PrefixGuid(CardUpgradeForestCurse.Name),
                Mod.PrefixGuid(CardUpgradeTrickOrTreat.Name),
                Mod.PrefixGuid(CardUpgradeSoak.Name),
                Mod.PrefixGuid(CardUpgradeMagicPowder.Name),
                
                Mod.PrefixGuid(CardUpgradeBurnUp.Name),
                Mod.PrefixGuid(CardUpgradeDoubleShock.Name),
            ]);
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}