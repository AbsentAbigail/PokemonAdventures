using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Enemies;

[UsedImplicitly]
public class Kadabra : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Kadabra")
            .WithCardType("Enemy")
            .SetStats(5, 2, 4)
            .SetSprites(
                Mod.GetSprite("Kadabra"),
                Mod.GetBackgroundSprite(BackgroundSprites.Moonflowers))
            .DropsBling(5)
            .EvolvesInto(Alakazam.Name)
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Psychic.Name),
                    Mod.SStack(WhenDebuffedApplyDebuffsToAttackerAndCleanseSelf.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}