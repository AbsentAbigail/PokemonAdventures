using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using Paralysis = PokemonMod.Builders.Keywords.Paralysis;

namespace PokemonMod.Builders.Upgrades;

[UsedImplicitly]
public class CardUpgradeLick : IUpgradeBuilder
{
    public DataFileBuilder<CardUpgradeData, CardUpgradeDataBuilder> Builder()
    {
        return new CardUpgradeDataBuilder(Mod.Instance)
            .Create(Name)
            .WithType(CardUpgradeData.Type.Charm)
            .WithImage(Mod.GetCharmSprite("Lick"))
            .WithTitle("TM - Lick")
            .WithText($"Apply {Mod.KeywordTag(Paralysis.Name)} equal target's debuffs")
            .InCharmPool()
            .SubscribeToAfterAllBuildEvent(charm =>
            {
                charm.attackEffects =
                [
                    Mod.SStack(InstantApplyParalysisEqualToDebuffs.Name),
                ];
                charm.targetConstraints =
                [
                    TargetConstraintHelper.DoesTrigger(),
                ];
                charm.becomesTargetedCard = true;
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}