using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Cards.FieldEffects;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.Scriptables.ScriptableAmounts;
using PokemonMod.StatusEffectImplementations;
using PokemonMod.Variables;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class WhenSnowfallPlayedDealEqualDamageToNonIce : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectApplyXWhenCertainCardPlayed>(Name)
            .WithText($"When {Mod.CardTag(Snowfall.Name)} triggers, deal damage equal to its intensity to all non-<sprite name={Types.Ice.Keyword()}>Pokemon")
            .WithStackable(false)
            .WithCanBeBoosted(false)
            .SubscribeToAfterAllBuildEvent<StatusEffectApplyXWhenCertainCardPlayed>(status =>
            {
                status.applyToFlags = StatusEffectApplyX.ApplyToFlags.Self | StatusEffectApplyX.ApplyToFlags.Allies | StatusEffectApplyX.ApplyToFlags.Enemies;
                status.dealDamage = true;
                status.doesDamage = true;
                status.countsAsHit = true;
                status.cardConstraints =
                [
                    TargetConstraintHelper.General<TargetConstraintIsSpecificCard>("Is Snowfall", constraint => constraint.allowedCards = [Mod.GetCard(Snowfall.Name)]),
                ];
                status.scriptableAmount = new Script<ScriptableWeatherIntensity>(
                    "Snowfall Intensity",
                    weather =>
                    {
                        weather.intensityEffect = Mod.GetStatus(Intensity.Name);
                        weather.weatherCard = Mod.GetCard(Snowfall.Name);
                    });
                status.applyConstraints =
                [
                    TargetConstraintHelper.IsPokemon(),
                    TargetConstraintHelper.IsOfTypes([Types.Ice.Name], not: true),
                ];
                status.onlyAllied = false;
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}