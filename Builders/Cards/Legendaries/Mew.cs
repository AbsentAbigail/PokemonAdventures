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
public class Mew : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        var random = new Random();
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, random.Next(10) != 0 ? "Mew" : "Bean")
            .SetStats(2, 0, 2)
            .SetSprites(
                Mod.GetSprite("Mew"),
                Mod.GetBackgroundSprite(BackgroundSprites.BubbleSky))
            .DropsBling(4)
            .IsLegendary()
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.attackEffects =
                [
                    Mod.SStack("Shroom"),
                    Mod.SStack("Overload"),
                    Mod.SStack(Burn.Name),
                    Mod.SStack("Snow"),
                    Mod.SStack(Paralysis.Name),
                    Mod.SStack(Sleep.Name),
                    Mod.SStack("Weakness"),
                ];
                card.startWithEffects =
                [
                    Mod.SStack(Types.Psychic.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}