using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Items;

[UsedImplicitly]
public class UltraBall : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateItem(Name, "Ultra Ball")
            .SetDamage(5)
            .CanPlayOnEnemy()
            .CanPlayOnFriendly(false)
            .SetSprites(
                Mod.GetSprite("UltraBall"),
                Mod.GetBackgroundSprite(BackgroundSprites.Pokeball))
            .WithValue(80)
            .IsPokeMartItem()
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.traits =
                [
                    Mod.TStack(Traits.Pokeball.Name),
                    Mod.TStack("Consume"),
                ];
                card.targetConstraints = Pokeball.Constraints();
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}