using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.StatusEffects;
using PokemonMod.Helpers;
using Sleep = PokemonMod.Builders.Keywords.Sleep;

namespace PokemonMod.Builders.Upgrades;

[UsedImplicitly]
public class CardUpgradeYawn : IUpgradeBuilder
{
    public DataFileBuilder<CardUpgradeData, CardUpgradeDataBuilder> Builder()
    {
        return new CardUpgradeDataBuilder(Mod.Instance)
            .Create(Name)
            .WithType(CardUpgradeData.Type.Charm)
            .WithImage(Mod.GetCharmSprite("Yawn"))
            .WithTitle("TM - Yawn")
            .WithText($"When debuffed, apply equal {Mod.KeywordTag(Sleep.Name)} to the attacker")
            .InCharmPool()
            .SubscribeToAfterAllBuildEvent(charm =>
            {
                charm.effects = [Mod.SStack(WhenDebuffedApplyEqualSleep.Name)];
                charm.targetConstraints =
                [
                    TargetConstraintHelper.General<TargetConstraintIsUnit>(),
                ];
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}