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
public class Machoke : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Machoke")
            .SetStats(6, 2, 5)
            .SetSprites(
                Mod.GetSprite("Machoke"),
                Mod.GetBackgroundSprite(BackgroundSprites.Battlefield))
            .DropsBling(4)
            .EvolvesInto(Machamp.Name)
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Fighting.Name),
                    Mod.SStack(OnCardPlayedAddBulletPunchToHand.Name),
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