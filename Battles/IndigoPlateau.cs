using BattleEditor;
using PokemonMod.Builders.Cards.Enemies;

namespace PokemonMod.Battles;

public static class IndigoPlateau
{
    public static void AddBattle()
    {
        new BattleDataEditor(Mod.Instance, "IndigoPlateau", 0)
            .SetSprite(Mod.GetMapSprite("FightErika")) // TODO :(
            .SetNameRef("Indigo Plateau")
            .AddBattleToLoader().LoadBattle(8, exclusivity: BattleStack.Exclusivity.removeAll)
            .EnemyDictionary(
                ('E', TrainerBugCatcher.Name)
            ).StartWavePoolData(0, "Wave 1")
            .ConstructWaves(3, 0, "E")
            .GiveMiniBossesCharms([TrainerBugCatcher.Name], "CardUpgradeHeart");
    }
}