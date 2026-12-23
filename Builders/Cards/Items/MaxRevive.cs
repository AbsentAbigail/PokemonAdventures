using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Items;

[UsedImplicitly]
public class MaxRevive : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateItem(Name, "Max Revive")
            .SetDamage(null)
            .NeedsTarget(false)
            .SetSprites(
                Mod.GetSprite("MaxRevive"),
                Mod.GetBackgroundSprite(BackgroundSprites.Pokeball))
            .WithValue(90)
            .IsPokeMartItem()
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(StatusEffects.MaxRevive.Name),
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