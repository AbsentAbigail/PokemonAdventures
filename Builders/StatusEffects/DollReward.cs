using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Cards.Items;
using PokemonMod.Builders.Interfaces;
using PokemonMod.Builders.Keywords;
using PokemonMod.GameSystems;
using PokemonMod.StatusEffectImplementations;

namespace PokemonMod.Builders.StatusEffects;

[UsedImplicitly]
public class DollReward : IStatusBuilder
{
    public DataFileBuilder<StatusEffectData, StatusEffectDataBuilder> Builder()
    {
        return new StatusEffectDataBuilder(Mod.Instance)
            .Create<StatusEffectExtraCardReward>(Name)
            .WithText($"On battle win, pick 1 of 3 random {Mod.KeywordTag(PokemonDoll.Name)} to add to your <Deck>")
            .WithStackable(false)
            .WithCanBeBoosted(false)
            .SubscribeToAfterAllBuildEvent<StatusEffectExtraCardReward>(status =>
            {
                status.ExtraReward = new ExtraRewardSystem.Reward
                {
                    Title = "Pick 1 of 3 Dolls",
                    Amount = 3,
                    Cards =
                    [
                        PikachuDoll.Name,
                        BlastoiseDoll.Name,
                        VenusaurDoll.Name,
                        CharizardDoll.Name,
                        TotodileDoll.Name,
                        CyndaquilDoll.Name,
                        ChikoritaDoll.Name,
                        MeowthDoll.Name,
                        LaprasDoll.Name,
                        JigglypuffDoll.Name,
                    ],
                };
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}