using BattleEditor;
using PokemonMod.Builders.Cards.Clunkers;
using PokemonMod.Builders.Cards.Enemies;
using PokemonMod.Builders.Cards.FieldEffects;
using PokemonMod.Builders.Upgrades;
using PokemonMod.Helpers;

namespace PokemonMod.Battles;

public static class LtSurgeGym
{
    public static void AddBattle()
    {
        new BattleDataEditor(Mod.Instance, "LtSurgeGym", 0)
            .SetSprite(Mod.GetMapSprite("FightSurge"))
            .SetNameRef("Vermilion City Gym")
            .AddBattleToLoader().LoadBattle(5, exclusivity: BattleStack.Exclusivity.removeAll)
            .EnemyDictionary(
                ('B', LtSurgeAndRaichu.Name),
                ('P', PowerPlant.Name),
                ('E', Electabuzz.Name),
                ('C', Chinchou.Name),
                ('L', Lanturn.Name),
                ('T', Teddiursa.Name),
                ('U', Ursaring.Name),
                ('R', Rain.Name)
            ).StartWavePoolData(0, "Wave 1: Surge")
            .ConstructWaves(3, 0, "ETPB", "CEPB")
            .StartWavePoolData(1, "Wave 2: Electabuzz")
            .ConstructWaves(3, 1, "ECUR", "ETLR")
            .StartWavePoolData(2, "Wave 3: Lanturn PowerPlant")
            .ConstructWaves(3, 2, "LLP", "LUP")
            .GiveMiniBossesCharms([LtSurgeAndRaichu.Name], "CardUpgradeAttackRemoveEffects", "CardUpgradeBoost", CardUpgradeAssurance.Name)
            .WithLickitung();
    }
}