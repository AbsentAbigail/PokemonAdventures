using BattleEditor;
using PokemonMod.Builders.Cards.Enemies;

namespace PokemonMod.Battles;

public static class GiovanniFight
{
    public static void AddBattle()
    {
        new BattleDataEditor(Mod.Instance, "GiovanniFight", 0)
            .SetSprite(Mod.GetMapSprite("FightErika")) // TODO :(
            .SetNameRef("Giovanni and Mewtwo")
            .AddBattleToLoader().LoadBattle(7, exclusivity: BattleStack.Exclusivity.removeAll)
            .EnemyDictionary(
                ('E', TrainerBugCatcher.Name)
            ).StartWavePoolData(0, "Wave 1")
            .ConstructWaves(3, 0, "E")
            .GiveMiniBossesCharms([TrainerBugCatcher.Name], "CardUpgradeHeart");
    }
}