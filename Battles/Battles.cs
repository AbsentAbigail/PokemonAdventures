using PokemonMod.Builders.Cards.Enemies;

namespace PokemonMod.Battles;

public static class Battles
{
    public static void AddBattles()
    {
        // Fight 1
        YoungsterFight.AddBattle();
        BugCatcherFight.AddBattle();

        // Fight 2
        LassFight.AddBattle();
        CamperFight.AddBattle();

        // Fight 3
        MistyGym.AddBattle();
        ErikaGym.AddBattle();
        PryceGym.AddBattle();

        // Fight 4
        BikerFight.AddBattle();
        PunkCoupleFight.AddBattle();

        // Fight 5
        BlackBeltFight.AddBattle();
        BoarderFight.AddBattle();

        // Fight 6
        LtSurgeGym.AddBattle();

        // Fight 7
        TeamRocketFight.AddBattle();
        PsychicInver.AddBattle();

        // Eye of the Storm
        // GiovanniFight.AddBattle();

        // Heart of the Storm
        // IndigoPlateau.AddBattle();
    }

    public static CardData[] GoldGivers()
    {
        return
        [
            Mod.GetCard(Meowth.Name),
            Mod.GetCard(Delibird.Name),
        ];
    }
}