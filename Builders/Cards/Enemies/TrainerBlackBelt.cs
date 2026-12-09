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
public class TrainerBlackBelt : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Black Belt")
            .WithCardType("Miniboss")
            .SetStats(35, null, 4)
            .DropsBling(17)
            .SetSprites(
                Mod.GetSprite("BlackBelt"),
                Mod.GetBackgroundSprite(BackgroundSprites.Battlefield))
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(OnCardPlayedAddFrenzyToDamagedAllies.Name),
                ];
            })
            .WithBossRewards([
                Mod.PrefixGuid(CardUpgradeRageFist.Name),
                Mod.PrefixGuid(CardUpgradeDizzyPunch.Name),
                Mod.PrefixGuid(CardUpgradeYawn.Name),
            ]);
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}