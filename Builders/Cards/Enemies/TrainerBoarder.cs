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
public class TrainerBoarder : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Boarder")
            .WithCardType("Miniboss")
            .SetStats(25, null, 4)
            .DropsBling(15)
            .SetSprites(
                Mod.GetSprite("Boarder"),
                Mod.GetBackgroundSprite(BackgroundSprites.Battlefield))
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(OnCardPlayedApplySnowToAllPokemon.Name),
                    Mod.SStack(WhenSnowfallPlayedDealEqualDamageToNonIce.Name),
                ];
            })
            .WithBossRewards([
                Mod.PrefixGuid(CardUpgradeShellSmash.Name),
                Mod.PrefixGuid(CardUpgradeWaterfall.Name),
                Mod.PrefixGuid(CardUpgradeMountainGale.Name),
            ]);
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}