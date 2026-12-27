using BattleEditor;
using PokemonMod.Builders.Cards.Clunkers;
using PokemonMod.Builders.Cards.Enemies;
using PokemonMod.Builders.Cards.FieldEffects;
using PokemonMod.Builders.Upgrades;
using PokemonMod.Helpers;

namespace PokemonMod.Battles;

public static class BoarderFight
{
    public static void AddBattle()
    {
        new BattleDataEditor(Mod.Instance, "Boarder Fight")
            .SetSprite(Mod.GetMapSprite("BoarderBelt"))
            .SetNameRef("Boarder")
            .AddBattleToLoader().LoadBattle(4, exclusivity: BattleStack.Exclusivity.removeAll)
            .EnemyDictionary(
                ('C', Cloyster.Name),
                ('S', Seadra.Name),
                ('R', Rain.Name),
                ('W', WhirlIslands.Name),
                ('I', Swinub.Name),
                ('E', Seel.Name),
                ('M', Mantine.Name),
                ('D', Dewgong.Name),
                ('F', Snowfall.Name),
                ('P', Piloswine.Name),
                ('B', TrainerBoarder.Name)
            ).StartWavePoolData(0, "Wave 1: Whirl Islands")
            .ConstructWaves(3, 0, "CSSRW", "CCSRW")
            .StartWavePoolData(1, "Wave 2: Swinub Seel")
            .ConstructWaves(3, 1, "IIE", "IEE", "MIE")
            .StartWavePoolData(2, "Wave 3: Boss")
            .ConstructWaves(3, 2, "DDFBP", "DPFBP", "MDFBP")
            .GiveMiniBossesCharms([TrainerBoarder.Name], "CardUpgradeSnowball", "CardUpgradeHeart", CardUpgradeMountainGale.Name)
            .FreeModify<BattleData>(battle =>
            {
                battle.goldGiverPool = Battles.GoldGivers();
            })
            .WithAce(Piloswine.Name, "CardUpgradeSnowball");
    }
}