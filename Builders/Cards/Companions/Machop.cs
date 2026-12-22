using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;
using PowerUpPunch = PokemonMod.Builders.Traits.PowerUpPunch;

namespace PokemonMod.Builders.Cards.Companions;

[UsedImplicitly]
public class Machop : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Machop")
            .SetStats(4, 1, 5)
            .SetSprites(
                Mod.GetSprite("Machop"),
                Mod.GetBackgroundSprite(BackgroundSprites.Battlefield))
            .DropsBling(4)
            .InUnitPool()
            .EvolvesInto(Machoke.Name)
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Fighting.Name),
                    Mod.SStack(OnCardPlayedAddBulletPunchToHand.Name),
                    Mod.SStack(WhenPunchPlayedGainAttack.Name),
                ];
                card.traits =
                [
                    Mod.TStack(PowerUpPunch.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}