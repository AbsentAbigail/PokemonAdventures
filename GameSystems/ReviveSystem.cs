using System.Collections.Generic;
using System.Linq;

namespace PokemonMod.GameSystems;

public class ReviveSystem : GameSystem
{
    public HashSet<CardData> DestroyedCards = [];

    public void OnEnable()
    {
        Events.OnBattleStart += BattleStart;
        Events.OnBattleLoaded += BattleLoaded;
        Events.OnEntityKilled += EntityDestroyed;
    }

    private void EntityDestroyed(Entity entity, DeathType arg1)
    {
        if (!entity.data.cardType.unit)
        {
            return;
        }

        DestroyedCards.Add(entity.data);
    }

    public void OnDisable()
    {
        Events.OnBattleStart -= BattleStart;
        Events.OnBattleLoaded -= BattleLoaded;
        Events.OnEntityKilled -= EntityDestroyed;
    }

    private static readonly string TrackerKey = Mod.PrefixGuid("ReviveTracker");
    private static readonly string BattleIdKey = Mod.PrefixGuid("ReviveTrackerBattleId");
    
    public void BattleStart()
    {
        DestroyedCards = [];
        SaveData();
    }

    public void BattleLoaded()
    {
        LoadData();
    }

    public void SaveData()
    {
        var id = Campaign.FindCharacterNode(References.Battle.player).id;
        SaveSystem.SaveCampaignData(Campaign.Data.GameMode, TrackerKey, id);
        SaveSystem.SaveCampaignData(Campaign.Data.GameMode, BattleIdKey, new SaveCollection<CardSaveData>(DestroyedCards.Select(card => card.Save()).ToArray()));
    }

    public void LoadData()
    {
        var id = Campaign.FindCharacterNode(References.Battle.player).id;
        if (SaveSystem.LoadCampaignData(Campaign.Data.GameMode, BattleIdKey, -1) != id)
        {
            return;
        }
        DestroyedCards = [.. SaveSystem.LoadCampaignData(Campaign.Data.GameMode, TrackerKey, new SaveCollection<CardSaveData>()).collection.Select(card => card.Load())];
    }
}