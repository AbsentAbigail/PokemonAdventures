using BattleEditor;
using PokemonMod.Builders.Cards.Enemies;
using PokemonMod.Builders.Upgrades;
using PokemonMod.Helpers;

namespace PokemonMod.Battles;

public static class YoungsterFight
{
    public static void AddBattle()
    {
        new BattleDataEditor(Mod.Instance, "Youngster Fight")
            .SetSprite(Mod.GetMapSprite("FightYoungster"))
            .SetNameRef("Youngster")
            .AddBattleToLoader().LoadBattle(0, exclusivity: BattleStack.Exclusivity.removeAll)
            .EnemyDictionary(
                ('P', Pidgey.Name),
                ('S', Spearow.Name),
                ('R', Rattata.Name),
                ('G', Gligar.Name),
                ('W', Wooper.Name),
                ('Y', TrainerYoungster.Name)
            ).StartWavePoolData(0, "Wave 1: Pidgey")
            .ConstructWaves(3, 0, "PSR", "PPS")
            .StartWavePoolData(1, "Wave 2: Support")
            .ConstructWaves(3, 1, "GR", "WW")
            .StartWavePoolData(2, "Wave 3: Boss")
            .ConstructWaves(3, 2, "SPYR", "GSYR", "WPYR")
            .GiveMiniBossesCharms([TrainerYoungster.Name], "CardUpgradeHeart", "CardUpgradeSpiky", CardUpgradeGrowl.Name)
            .FreeModify<BattleData>(battle =>
            {
                battle.goldGiverPool = Battles.GoldGivers();
            })
            .WithAce(Rattata.Name, "CardUpgradePlink");
    }
}