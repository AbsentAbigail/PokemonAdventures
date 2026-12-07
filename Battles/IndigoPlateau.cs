using BattleEditor;
using PokemonMod.Builders.Cards.Enemies;
using PokemonMod.Builders.Cards.FieldEffects;

namespace PokemonMod.Battles;

public static class IndigoPlateau
{
    public static void AddBattle()
    {
        new BattleDataEditor(Mod.Instance, "IndigoPlateau", 0)
            .SetSprite("FightErika.png") // TODO :(
            .SetNameRef("Indigo Plateau")
            .AddBattleToLoader().LoadBattle(8, exclusivity: BattleStack.Exclusivity.removeAll)
            .EnemyDictionary(
                ('E', TrainerBugCatcher.Name)
            ).StartWavePoolData(0, "Wave 1")
            .ConstructWaves(3, 0, "E")
            .GiveMiniBossesCharms([TrainerBugCatcher.Name], "CardUpgradeHeart");
    }
}