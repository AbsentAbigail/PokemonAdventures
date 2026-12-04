using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.Traits;
using PokemonMod.Builders.Upgrades;
using PokemonMod.Helpers;
using PokemonMod.Scriptables.ScriptableImages;
using PokemonMod.Variables;

namespace PokemonMod.Builders.Cards.Enemies;

[UsedImplicitly]
public class TrainerPunkCouple : ICardBuilder
{
    public DataFileBuilder<CardData, CardDataBuilder> Builder()
    {
        return new CardDataBuilder(Mod.Instance)
            .CreateUnit(Name, "Punk Couple")
            .WithCardType("Miniboss")
            .SetStats(30, null, 3)
            .DropsBling(15)
            .SetSprites(
                Mod.GetSprite("PunkCouple1"),
                Mod.GetBackgroundSprite(BackgroundSprites.Moonflowers))
            .SubscribeToAfterAllBuildEvent(card =>
            {
                card.traits =
                [
                    Mod.TStack(TagTeamPunkCouple.Name),
                ];

                var scriptableCardImage = Mod.CreateScriptableCardImage<TagTeamImageBackground>("Tag Team Punk Couple Image");
                scriptableCardImage.sprite1 = Mod.GetSprite("PunkCouple1");
                scriptableCardImage.backgroundSprite1 = Mod.GetBackgroundSprite(BackgroundSprites.Moonflowers);
                scriptableCardImage.sprite2 = Mod.GetSprite("PunkCouple2");
                scriptableCardImage.backgroundSprite2 = Mod.GetBackgroundSprite(BackgroundSprites.Graveyard);
                card.scriptableImagePrefab = scriptableCardImage;
            })
            .WithBossRewards([
                Mod.PrefixGuid(CardUpgradeWillOWisp.Name),
                Mod.PrefixGuid(CardUpgradeAssurance.Name),
                Mod.PrefixGuid(CardUpgradeScreech.Name),
            ]);
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}