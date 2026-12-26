using BattleEditor;
using PokemonMod.Builders.Cards.Clunkers;
using PokemonMod.Builders.Cards.Enemies;
using PokemonMod.Builders.Cards.FieldEffects;
using PokemonMod.Builders.Upgrades;
using PokemonMod.Helpers;

namespace PokemonMod.Battles;

public static class BlackBeltFight
{
    public static void AddBattle()
    {
        new BattleDataEditor(Mod.Instance, "Black Belt Fight")
            .SetSprite(Mod.GetMapSprite("FightBlackBelt"))
            .SetNameRef("Black Belt")
            .AddBattleToLoader().LoadBattle(4, exclusivity: BattleStack.Exclusivity.removeAll)
            .EnemyDictionary(
                ('M', Mankey.Name),
                ('P', Primeape.Name),
                ('R', Raticate.Name),
                ('G', Graveler.Name),
                ('K', Kangaskhan.Name),
                ('Q', Quagsire.Name),
                ('S', Sandstorm.Name),
                ('Z', SafariZone.Name),
                ('B', TrainerBlackBelt.Name)
            ).StartWavePoolData(0, "Wave 1: Mankey")
            .ConstructWaves(3, 0, "MRZK", "MQS")
            .StartWavePoolData(1, "Wave 2: Primeape and Graveler")
            .ConstructWaves(3, 1, "PPG", "RPG")
            .StartWavePoolData(2, "Wave 3: Boss")
            .ConstructWaves(3, 2, "QSZBK", "PSBK")
            .GiveMiniBossesCharms([TrainerBlackBelt.Name], "CardUpgradeSun", "CardUpgradeFrosthand", CardUpgradeDizzyPunch.Name)
            .FreeModify<BattleData>(battle =>
            {
                battle.goldGiverPool = Battles.GoldGivers();
            })
            .WithAce(Kangaskhan.Name, "CardUpgradeCloudberry");
    }
}