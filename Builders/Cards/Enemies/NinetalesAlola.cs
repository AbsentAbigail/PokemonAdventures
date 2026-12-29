using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Enemies;

[UsedImplicitly]
public class NinetalesAlola : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Ninetales")
            .WithCardType("Enemy")
            .SetStats(6, 3, 4)
            .SetSprites(
                Mod.GetSprite("NinetalesAlola"),
                Mod.GetBackgroundSprite(BackgroundSprites.Winter))
            .DropsBling(5)
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Ice.Name),
                    Mod.SStack(Types.Fairy.Name),
                    Mod.SStack(OnCardPlayedSnowyIncreasePositiveStatusOfAlliesInRow.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}