using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.Scriptables.TargetConstraints;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Items;

[UsedImplicitly]
public class Eviolite : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateItem(Name, "Eviolite")
            .SetDamage(null)
            .SetSprites(
                Mod.GetSprite("Eviolite"),
                Mod.GetBackgroundSprite(BackgroundSprites.Evolution))
            .WithValue(50)
            .InItemPool()
            .IsPokeMartItem()
            .WithText("Can only play on Pokemon that can evolve")
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.attackEffects =
                [
                    Mod.SStack("Increase Max Health", 3),
                    Mod.SStack("Shell", 3),
                ];
                card.targetConstraints =
                [
                    TargetConstraintHelper.General<TargetConstraintCanEvolve>(),
                    TargetConstraintHelper.IsPokemon(),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}