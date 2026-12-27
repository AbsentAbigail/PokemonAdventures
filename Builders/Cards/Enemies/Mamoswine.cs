using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Enemies;

[UsedImplicitly]
public class Mamoswine : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Mamoswine")
            .WithCardType("Enemy")
            .SetStats(13, 4, 4)
            .SetSprites(
                Mod.GetSprite("Mamoswine"),
                Mod.GetBackgroundSprite(BackgroundSprites.Winter))
            .DropsBling(10)
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Ice.Name),
                    Mod.SStack(Types.Ground.Name),
                    Mod.SStack(WhenAttackIncreasesCastSnowfall.Name),
                    Mod.SStack(OnCardPlayedSnowyGainAttack.Name, 3),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}