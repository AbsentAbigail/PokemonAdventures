using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Enemies;

[UsedImplicitly]
public class PryceAndLapras2 : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Pryce and Lapras")
            .WithCardType("Boss")
            .SetStats(30, 1, 3)
            .SetSprites(
                Mod.GetSprite("PryceAndLapras2"),
                Mod.GetBackgroundSprite(BackgroundSprites.Winter))
            .DropsBling(27)
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Water.Name),
                    Mod.SStack(Types.Ice.Name),
                    Mod.SStack(WhenSnowfallDestroyedCastSnowfall.Name),
                    Mod.SStack(WhenSnowfallPlayedApplySafeguardAndCountdownToAllies.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}