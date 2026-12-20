using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Companions;

[UsedImplicitly]
public class Kabuto : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Kabuto")
            .SetStats(8, 2, 5)
            .SetSprites(
                Mod.GetSprite("Kabuto"),
                Mod.GetBackgroundSprite(BackgroundSprites.Cave))
            .DropsBling(4)
            .EvolvesInto(Kabutops.Name)
            .WithAncientFrame()
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Rock.Name),
                    Mod.SStack(Types.Water.Name),
                    Mod.SStack("Scrap"),
                    Mod.SStack("On Turn Apply Shell To Self", 3),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}