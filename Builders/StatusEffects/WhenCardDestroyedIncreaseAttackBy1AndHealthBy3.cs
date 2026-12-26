using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class WhenCardDestroyedIncreaseAttackBy1AndHealthBy3 : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectApplyXWhenCardDestroyed>(Name)
            .WithText("When a card is destroyed, gain 3<keyword=health> and 1<keyword=attack>")
            .WithStackable(false)
            .WithCanBeBoosted(false)
            .SubscribeToAfterAllBuildEvent<StatusEffectApplyXWhenCardDestroyed>(status =>
            {
                status.effectToApply = Mod.GetStatus(InstantMultiple3Health1Attack.Name);
                status.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self;
                status.mustBeOnBoard = false;
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}