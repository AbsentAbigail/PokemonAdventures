using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Enemies;

[UsedImplicitly]
public class Electabuzz : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Electabuzz")
            .WithCardType("Enemy")
            .SetStats(7, 3, 4)
            .SetSprites(
                Mod.GetSprite("Electabuzz"),
                Mod.GetBackgroundSprite(BackgroundSprites.Surge))
            .DropsBling(6)
            // .EvolvesInto(Electivire.Name)
            .WithText("I don't evolve yet :(")
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.startWithEffects =
                [
                    Mod.SStack(Types.Electric.Name),
                    Mod.SStack(OnHitDealDamageEqualToTargetParalysis.Name),
                    Mod.SStack(WhenHitApplyParalysisToAttacker.Name, 2),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}