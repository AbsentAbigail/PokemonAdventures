using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.StatusEffectImplementations;
using UnityEngine;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class IncreaseUses : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectIncreaseUses>(Name)
            .WithText($"Can be played <{{a}}> additional times before being discarded  (<color=#{Color.gray.ToHexRGB()}>{{0}}</color>)")
            .WithStackable(true)
            .WithCanBeBoosted(true)
            .WithTextInsert("-/-");
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}