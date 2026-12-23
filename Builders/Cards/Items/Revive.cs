using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Items;

[UsedImplicitly]
public class Revive : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateItem(Name, "Revive")
            .SetDamage(null)
            .NeedsTarget(false)
            .SetSprites(
                Mod.GetSprite("Revive"),
                Mod.GetBackgroundSprite(BackgroundSprites.Pokeball))
            .WithValue(60)
            .InItemPool()
            .IsPokeMartItem()
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(StatusEffects.Revive.Name),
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