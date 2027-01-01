using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.StatusEffectImplementations;
using WildfrostHopeMod.VFX;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class Safeguard : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectLumBerry>(Name)
            .WithStackable(true)
            .WithCanBeBoosted(false)
            .WithType("safeguard")
            .SubscribeToAfterAllBuildEvent<StatusEffectLumBerry>(status =>
            {
                status.doNothing = Mod.GetStatus(InstantDoNothing.Name);
                status.eventPriority = -1000; // act after other when debuffed effects

                status.targetConstraints =
                [
                    TargetConstraintHelper.General<TargetConstraintIsUnit>(),
                ];
            })
            .Subscribe_WithStatusIcon("safeguard");
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}