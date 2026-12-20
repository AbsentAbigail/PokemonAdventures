using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Companions;

[UsedImplicitly]
public class Kabutops : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Kabutops")
            .SetStats(8, 4, 5)
            .SetSprites(
                Mod.GetSprite("Kabutops"),
                Mod.GetBackgroundSprite(BackgroundSprites.Cave))
            .DropsBling(5)
            .WithAncientFrame()
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Rock.Name),
                    Mod.SStack(Types.Water.Name),
                    Mod.SStack("Scrap"),
                    Mod.SStack("On Turn Apply Shell To Self", 3),
                    Mod.SStack(OnCardPlayedApplyScrapToSelf.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}