using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Cards.FieldEffects;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Helpers;
using PokemonMod.Scriptables.ScriptableAmounts;
using PokemonMod.StatusEffectImplementations;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class WhileSunnyImmuneToDebuffs : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectImmuneToStatus>(Name)
            .WithStackable(false)
            .WithCanBeBoosted(false)
            .SubscribeToAfterAllBuildEvent<StatusEffectImmuneToStatus>(status =>
            {
                status.replaceWith = Mod.GetStatus(InstantDoNothing.Name);
                status.debuffs = true;
                status.reduce = true;
                status.conditions =
                [
                    TargetConstraintHelper.WeatherActive(HarshSunlight.Name),
                ];
                status.scriptableAmount = new Script<ScriptableWeatherIntensity>(weather =>
                {
                    weather.intensityEffect = Mod.GetStatus(Intensity.Name);
                    weather.weatherCard = Mod.GetCard(HarshSunlight.Name);
                });
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}