using BattleEditor;
using PokemonMod.Builders.Cards.Enemies;
using PokemonMod.Builders.Upgrades;
using PokemonMod.Helpers;

namespace PokemonMod.Battles;

public static class BugCatcherFight
{
    public static void AddBattle()
    {
        new BattleDataEditor(Mod.Instance, "Bug Catcher Fight")
            .SetSprite(Mod.GetMapSprite("FightBugCatcher"))
            .SetNameRef("Bug Catcher")
            .AddBattleToLoader().LoadBattle(0, exclusivity: BattleStack.Exclusivity.removeAll)
            .EnemyDictionary(
                ('L', Ledyba.Name),
                ('S', Spinarak.Name),
                ('C', Caterpie.Name),
                ('N', Nidoran.Name),
                ('W', Weedle.Name),
                ('B', TrainerBugCatcher.Name)
            ).StartWavePoolData(0, "Wave 1: Ledyba")
            .ConstructWaves(3, 0, "LLS", "LCS")
            .StartWavePoolData(1, "Wave 2: Nidoran")
            .ConstructWaves(3, 1, "NN")
            .StartWavePoolData(2, "Wave 3: Boss")
            .ConstructWaves(3, 2, "WCCLBW", "WCSBW")
            .GiveMiniBossesCharms([TrainerBugCatcher.Name], "CardUpgradeAcorn", "CardUpgradeSun", CardUpgradeStunSpore.Name)
            .FreeModify<BattleData>(battle =>
            {
                battle.goldGiverPool = Battles.GoldGivers();
            })
            .WithAce(Weedle.Name, "CardUpgradeShroom");
    }
}