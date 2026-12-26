using BattleEditor;
using PokemonMod.Builders.Cards.Clunkers;
using PokemonMod.Builders.Cards.Enemies;
using PokemonMod.Builders.Cards.FieldEffects;
using PokemonMod.Builders.Upgrades;
using PokemonMod.Helpers;

namespace PokemonMod.Battles;

public static class TeamRocketFight
{
    public static void AddBattle()
    {
        new BattleDataEditor(Mod.Instance, "Team Rocket Fight")
            .SetSprite(Mod.GetMapSprite("FightTeamRocket"))
            .SetNameRef("TeamRocket")
            .AddBattleToLoader().LoadBattle(6, exclusivity: BattleStack.Exclusivity.removeAll)
            .EnemyDictionary(
                ('K', Koffing.Name),
                ('L', Weepinbell.Name),
                ('H', Houndoom.Name),
                ('S', HarshSunlight.Name),
                ('E', Ekans.Name),
                ('W', Wobbuffet.Name),
                ('A', Arbok.Name),
                ('V', Victreebel.Name),
                ('Z', Weezing.Name),
                ('O', Octillery.Name),
                ('G', Golbat.Name),
                ('B', JessieAndJames.Name),
                ('M', MeowthBoss.Name),
                ('R', RocketBalloon.Name)
            ).StartWavePoolData(0, "Wave 1: Koffing, Houndoom, Sun")
            .ConstructWaves(3, 0, "KLHS", "KEHS")
            .StartWavePoolData(1, "Wave 2: Support")
            .ConstructWaves(3, 1, "WAV", "AZO", "WZG")
            .StartWavePoolData(2, "Wave 3: Boss")
            .ConstructWaves(3, 2, "AZBMR")
            .GiveMiniBossesCharms([JessieAndJames.Name], "CardUpgradeBlock", "CardUpgradeAcorn", CardUpgradeSafeguard.Name)
            .GiveMiniBossesCharms([MeowthBoss.Name], "CardUpgradeInk", "CardUpgradeShroom", CardUpgradeDestinyBond.Name)
            .FreeModify<BattleData>(battle =>
            {
                battle.goldGiverPool = Battles.GoldGivers();
            })
            .WithAce(RocketBalloon.Name, "CardUpgradeScrap");
    }
}