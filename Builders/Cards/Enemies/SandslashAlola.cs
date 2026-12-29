using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Enemies;

[UsedImplicitly]
public class SandslashAlola : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Sandslash")
            .WithCardType("Enemy")
            .SetStats(3, 5, 4)
            .SetSprites(
                Mod.GetSprite("SandslashAlola"),
                Mod.GetBackgroundSprite(BackgroundSprites.Winter))
            .DropsBling(6)
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Ice.Name),
                    Mod.SStack(Types.Steel.Name),
                    Mod.SStack("Block"),
                    Mod.SStack(OnTurnSnowyCountDownAnExtraTime.Name),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}