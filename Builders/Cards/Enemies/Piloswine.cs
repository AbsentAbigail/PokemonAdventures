using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Enemies;

[UsedImplicitly]
public class Piloswine : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Piloswine")
            .WithCardType("Enemy")
            .SetStats(9, 2, 4)
            .SetSprites(
                Mod.GetSprite("Piloswine"),
                Mod.GetBackgroundSprite(BackgroundSprites.Winter))
            .DropsBling(6)
            .EvolvesInto(Mamoswine.Name)
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.attackEffects =
                [
                    Mod.SStack(InstantSnowyApplySnow.Name, 2),
                ];
                card.startWithEffects =
                [
                    Mod.SStack(Types.Ice.Name),
                    Mod.SStack(Types.Ground.Name),
                    Mod.SStack(WhenEnemyIsSnowedCastSnow.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}