using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Items;

[UsedImplicitly]
public class RareCandy : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateItem(Name, "Rare Candy")
            .SetDamage(null)
            .CanPlayOnEnemy(false)
            .CanPlayOnHand()
            .SetSprites(
                Mod.GetSprite("RareCandy"),
                Mod.GetBackgroundSprite(BackgroundSprites.Evolution))
            .WithValue(30)
            .IsPokeMartItem()
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.attackEffects =
                [
                    Mod.SStack(InstantChooseEvolution.Name),
                ];
                card.traits =
                [
                    Mod.TStack("Consume"),
                ];
                
                // Cards that can be canceled cannot have charms
                card.charmSlots = 0;
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}