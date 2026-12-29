using BattleEditor;
using PokemonMod.Builders.Cards.Enemies;
using PokemonMod.Builders.Cards.FieldEffects;
using PokemonMod.Helpers;

namespace PokemonMod.Battles;

public static class PryceGym
{
    public static void AddBattle()
    {
        new BattleDataEditor(Mod.Instance, "PryceGym", 0)
            .SetSprite(Mod.GetMapSprite("FightPryce"))
            .SetNameRef("Mahogany Town Gym")
            .AddBattleToLoader().LoadBattle(2, exclusivity: BattleStack.Exclusivity.removeAll)
            .EnemyDictionary(
                ('B', PryceAndLapras.Name),
                ('M', MrMimeGalar.Name),
                ('w', Swinub.Name),
                ('P', Piloswine.Name),
                ('V', VulpixAlola.Name),
                ('N', NinetalesAlola.Name),
                ('R', SandshrewAlola.Name),
                ('S', SandslashAlola.Name),
                ('F', Snowfall.Name)
            ).StartWavePoolData(0, "Wave 1: Pryce")
            .ConstructWaves(3, 0, "FwBM", "VFBM", "VRBF")
            .StartWavePoolData(1, "Wave 2: Pilowswine")
            .ConstructWaves(3, 1, "VPR", "RPw", "PP")
            .StartWavePoolData(2, "Wave 3: Snowfall")
            .ConstructWaves(3, 2, "NFR", "SFV", "PFM")
            .GiveMiniBossesCharms([PryceAndLapras.Name], "CardUpgradeBattle", "CardUpgradeSnowball", "CardUpgradeFrenzyReduceAttack")
            .WithLickitung();
    }
}