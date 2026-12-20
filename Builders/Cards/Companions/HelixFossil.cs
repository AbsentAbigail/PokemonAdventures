using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Companions;

[UsedImplicitly]
public class HelixFossil : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Helix Fossil")
            .SetStats(null, null, 0)
            .SetSprites(
                Mod.GetSprite("HelixFossil"),
                Mod.GetBackgroundSprite(BackgroundSprites.Cave))
            .WithValue(100)
            .IsPokeMartUnit()
            .EvolvesInto(Omanyte.Name)
            .WithAncientFrame()
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack("Scrap"),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}