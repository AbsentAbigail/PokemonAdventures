using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.Upgrades;
using PokemonMod.Helpers;
using PokemonMod.Variables;
using TagTeamJessieAndJames = PokemonMod.Builders.Traits.TagTeamJessieAndJames;

namespace PokemonMod.Builders.Cards.Enemies;

[UsedImplicitly]
public class JessieAndJames : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Jessie & James")
            .WithCardType("Miniboss")
            .SetStats(50, null, 1)
            .DropsBling(20)
            .SetSprites(
                Mod.GetSprite("JessieAndJames"),
                Mod.GetBackgroundSprite(BackgroundSprites.Battlefield))
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.traits =
                [
                    Mod.TStack(TagTeamJessieAndJames.Name),
                ];
            })
            .WithBossRewards([
                Mod.PrefixGuid(CardUpgradeMemento.Name),
                Mod.PrefixGuid(CardUpgradeDestinyBond.Name),
                Mod.PrefixGuid(CardUpgradeSafeguard.Name),
            ]);
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}