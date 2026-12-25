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
public class LtSurgeAndRaichu : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Lt. Surge And Raichu")
            .WithCardType("Boss")
            .SetStats(50, 5, 3)
            .SetSprites(
                Mod.GetSprite("LtSurgeAndRaichu"),
                Mod.GetBackgroundSprite(BackgroundSprites.Surge))
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Electric.Name),
                    Mod.SStack(WhenCardDestroyedApplyParalysisToPokemon.Name),
                    Mod.SStack(SurgeAndRaichuPhase2.Name),
                ];
                card.traits =
                [
                    Mod.TStack("Backline"),
                ];
            })
            .WithBossRewards([
                Mod.PrefixGuid(CardUpgradeWonderTrade.Name),
            ]);
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}