using BattleEditor;
using PokemonMod.Builders.Cards.Enemies;
using PokemonMod.Builders.Cards.FieldEffects;

namespace PokemonMod.Battles;

public static class GiovanniFight
{
    public static void AddBattle()
    {
        new BattleDataEditor(Mod.Instance, "GiovanniFight", 0)
            .SetSprite("FightErika.png") // TODO :(
            .SetNameRef("Giovanni and Mewtwo")
            .AddBattleToLoader().LoadBattle(7, exclusivity: BattleStack.Exclusivity.removeAll)
            .EnemyDictionary(
                ('E', TrainerBugCatcher.Name)
            ).StartWavePoolData(0, "Wave 1")
            .ConstructWaves(3, 0, "E")
            .GiveMiniBossesCharms([TrainerBugCatcher.Name], "CardUpgradeHeart");
    }
}