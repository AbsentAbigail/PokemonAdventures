using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Enemies;

[UsedImplicitly]
public class Swinub : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Swinub")
            .WithCardType("Enemy")
            .SetStats(5, 1, 4)
            .SetSprites(
                Mod.GetSprite("Swinub"),
                Mod.GetBackgroundSprite(BackgroundSprites.Winter))
            .DropsBling(4)
            .EvolvesInto(Piloswine.Name)
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Ice.Name),
                    Mod.SStack(Types.Ground.Name),
                    Mod.SStack(WhenHitCastSnowfall.Name),
                    Mod.SStack(OnCardPlayedSnowyGainHealth.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}