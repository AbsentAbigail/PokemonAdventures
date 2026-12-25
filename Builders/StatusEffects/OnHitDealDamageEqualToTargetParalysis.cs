using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.StatusEffectImplementations;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class OnHitDealDamageEqualToTargetParalysis : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectApplyXOnHitScriptableTarget>(Name)
            .WithText($"Deal additional damage equal to targets {Mod.KeywordTag(Keywords.Paralysis.Name)}")
            .WithStackable(false)
            .WithCanBeBoosted(false)
            .SubscribeToAfterAllBuildEvent<StatusEffectApplyXOnHitScriptableTarget>(status =>
            {
                status.applyToFlags = StatusEffectApplyX.ApplyToFlags.Target;
                status.applyEqualAmount = true;
                status.targetScriptableAmount = new Script<ScriptableCurrentStatus>(t => t.statusType = Mod.GetStatus(Paralysis.Name).type);
                status.dealDamage = true;
                status.doesDamage = true;
                status.countsAsHit = true;
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}