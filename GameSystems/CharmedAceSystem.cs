using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PokemonMod.Helpers;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PokemonMod.GameSystems;

public class CharmedAceSystem : GameSystem
{
    public static Profile[] Profiles = [];
    
    public void OnEnable()
    {
        Events.OnCampaignGenerated += RunStartScripts;
    }

    public void OnDisable()
    {
        Events.OnCampaignGenerated -= RunStartScripts;
    }

    private static async Task RunStartScripts()
    {
        var routine = new Routine(AddCharms());
        while (routine.IsRunning)
        {
            await Task.Delay(5);
        }
    }

    private static IEnumerator AddCharms()
    {
        using var enumerator = References.Campaign.nodes.GetEnumerator();
        while (enumerator.MoveNext())
        {
            var current = enumerator.Current;
            if (current!.type.isBattle)
            {
                AddUpgrade(current.data.GetSaveCollection<BattleWaveManager.WaveData>("waves"));
            }
        }
        yield break;
    }

    private static void AddUpgrade(BattleWaveManager.WaveData[] waves)
    {
        foreach (var wave in waves)
        {
            if (!wave.isBossWave)
            {
                continue;
            }

            var index = wave.Count - 1;
            var cardData = wave.PeekCardData(index);
            if (!cardData)
            {
                continue;
            }
            
            var upgrade = GetUpgrade(cardData);
            if (upgrade == null)
            {
                continue;
            }
            
            wave.AddUpgradeToCard(index, upgrade.Clone());
        }
    }

    private static CardUpgradeData GetUpgrade(CardData cardData)
    {
        return Profiles.Where(profile => profile.CardDataName.name == cardData.name).Select(profile => profile.Upgrade).FirstOrDefault();
    }

    public struct Profile
    {
        public CardData CardDataName;
        public CardUpgradeData Upgrade;
    }
}