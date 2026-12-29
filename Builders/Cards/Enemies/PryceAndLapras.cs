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
public class PryceAndLapras : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Pryce and Lapras")
            .WithCardType("Boss")
            .SetStats(20, 4, 5)
            .SetSprites(
                Mod.GetSprite("PryceAndLapras"),
                Mod.GetBackgroundSprite(BackgroundSprites.Winter))
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Water.Name),
                    Mod.SStack(Types.Ice.Name),
                    Mod.SStack(WhenSnowfallPlayedApplySafeguardToAlliesAndSelf.Name),
                    Mod.SStack(Phase2PryceAndLapras.Name),
                ];
            })
            .WithBossRewards([
                Mod.PrefixGuid(CardUpgradeLinkCable.Name),
            ]);
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}