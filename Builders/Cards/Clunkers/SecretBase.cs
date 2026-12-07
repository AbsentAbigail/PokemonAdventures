using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Clunkers;

[UsedImplicitly]
public class SecretBase : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Secret Base")
            .WithCardType("Clunker")
            .SetStats()
            .SetSprites(
                Mod.GetSprite("SecretBase"),
                Mod.GetBackgroundSprite(BackgroundSprites.Cave))
            .WithValue(40)
            .InItemPool()
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack("Scrap", 2),
                    Mod.SStack(DollReward.Name),
                ];
            });
    }

    // ReSharper disable once MemberCanBePrivate.Global
    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}