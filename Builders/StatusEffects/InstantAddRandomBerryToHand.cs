using System.Linq;
using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.StatusEffectImplementations;
using PokemonMod.Variables;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class InstantAddRandomBerryToHand : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectInstantSummonRandomFromPool>(Name)
            .WithStackable(true)
            .WithCanBeBoosted(false)
            .SubscribeToAfterAllBuildEvent<StatusEffectInstantSummonRandomFromPool>(status =>
            {
                status.pool = CardPools.GetFullPool(CardPools.BerryKey).Select(Mod.GetCard).ToArray();
                status.targetSummon = Mod.GetStatusOf<StatusEffectSummon>(SummonDummy.Name);
                status.canSummonMultiple = true;
                status.summonPosition = StatusEffectInstantSummon.Position.Hand;
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}