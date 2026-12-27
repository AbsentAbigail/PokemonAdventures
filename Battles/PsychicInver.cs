using BattleEditor;
using PokemonMod.Builders.Cards.Clunkers;
using PokemonMod.Builders.Cards.Enemies;
using PokemonMod.Helpers;

namespace PokemonMod.Battles;

public static class PsychicInver
{
    public static void AddBattle()
    {
        new BattleDataEditor(Mod.Instance, "Psychic Inver")
            .SetSprite(Mod.GetMapSprite("FightInver"))
            .SetNameRef("Inver")
            .AddBattleToLoader().LoadBattle(6, exclusivity: BattleStack.Exclusivity.removeAll)
            .EnemyDictionary(
                ('R', RuinOfAlph.Name),
                ('N', Venonat.Name),
                ('V', Venomoth.Name),
                ('M', Murkrow.Name),
                ('A', Abra.Name),
                ('K', Kadabra.Name),
                ('Z', Alakazam.Name),
                ('G', Girafarig.Name),
                ('U', Misdreavus.Name),
                ('B', TrainerInver.Name)
            ).StartWavePoolData(0, "Wave 1: Inver")
            .ConstructWaves(3, 0, "AAKMBR")
            .StartWavePoolData(1, "Wave 2: Support 1")
            .ConstructWaves(3, 1, "VUGM")
            .StartWavePoolData(2, "Wave 3: Support 2")
            .ConstructWaves(3, 2, "KMGV")
            .GiveMiniBossesCharms([TrainerInver.Name], "CardUpgradeAcorn", "CardUpgradeHeart", "CardUpgradeSpiky")
            .FreeModify<BattleData>(battle =>
            {
                battle.goldGiverPool = Battles.GoldGivers();
            })
            .WithAce(Gliscor.Name, "CardUpgradeAttackAndHealth");
    }
}