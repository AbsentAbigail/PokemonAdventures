using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Builders.Traits;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Companions;

[UsedImplicitly]
public class Machamp : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Machamp")
            .SetStats(8, 2, 5)
            .SetSprites(
                Mod.GetSprite("Machamp"),
                Mod.GetBackgroundSprite(BackgroundSprites.Battlefield))
            .DropsBling(4)
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Fighting.Name),
                    Mod.SStack(OnCardPlayedAddBulletPunchToHand.Name, 2),
                    Mod.SStack(WhenPunchPlayedGainAttack.Name, 2),
                ];
                card.traits =
                [
                    Mod.TStack(PowerUpPunch.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}