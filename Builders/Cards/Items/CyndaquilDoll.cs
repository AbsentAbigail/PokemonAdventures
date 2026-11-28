using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Builders.Traits;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Items;

[UsedImplicitly]
public class CyndaquilDoll : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateItem(Name, "Cyndaquil Doll")
            .SetDamage(null)
            .SetSprites(
                Mod.GetSprite("CyndaquilDoll"),
                Mod.GetBackgroundSprite(BackgroundSprites.Lorelei))
            .WithValue(50)
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.attackEffects =
                [
                    Mod.SStack("Spice"),
                ];
                card.startWithEffects =
                [
                    Mod.SStack(WhenDrawnApplySpiceToItemsInHand.Name),
                ];
                card.traits =
                [
                    Mod.TStack(PokeMerch.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}