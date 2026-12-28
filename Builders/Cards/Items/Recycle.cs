using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Items;

[UsedImplicitly]
public class Recycle : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateItem(Name, "Recycle")
            .NeedsTarget(false)
            .SetSprites(
                Mod.GetSprite("Recycle"),
                Mod.GetBackgroundSprite(BackgroundSprites.Pollution))
            .WithValue(70)
            .InItemPool()
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(OnCardPlayedRestoreConsumedCard.Name),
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