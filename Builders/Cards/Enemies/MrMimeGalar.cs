using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Enemies;

[UsedImplicitly]
public class MrMimeGalar : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Mr. Mime")
            .WithCardType("Enemy")
            .SetStats(5, 1, 5)
            .SetSprites(
                Mod.GetSprite("MrMimeGalar"),
                Mod.GetBackgroundSprite(BackgroundSprites.Winter))
            .DropsBling(5)
            .EvolvesInto(MrRime.Name)
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Ice.Name),
                    Mod.SStack(Types.Psychic.Name),
                    Mod.SStack("On Card Played Apply Block To Self"),
                    Mod.SStack(OnCardPlayedSnowyApplyBlockToAllyInFront.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}