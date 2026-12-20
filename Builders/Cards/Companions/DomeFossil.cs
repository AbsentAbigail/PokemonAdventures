using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Companions;

[UsedImplicitly]
public class DomeFossil : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Dome Fossil")
            .SetStats(null, null, 0)
            .SetSprites(
                Mod.GetSprite("DomeFossil"),
                Mod.GetBackgroundSprite(BackgroundSprites.Cave))
            .WithValue(100)
            .IsPokeMartUnit()
            .EvolvesInto(Kabuto.Name)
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