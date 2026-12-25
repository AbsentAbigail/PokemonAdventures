using System;
using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Legendaries;

[UsedImplicitly]
public class Celebi : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        var random = new Random();
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, random.Next(10) != 0 ? "Celebi" : "Spring Onion")
            .SetStats(7, 2, 2)
            .SetSprites(
                Mod.GetSprite("Celebi"),
                Mod.GetBackgroundSprite(BackgroundSprites.IlexForest))
            .DropsBling(4)
            .IsLegendary()
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Psychic.Name),
                    Mod.SStack(Types.Grass.Name),
                    Mod.SStack(OnCardPlayedCountUpWaveBell.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}