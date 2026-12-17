using HarmonyLib;
using PokemonMod.Builders.CampaignNodeTypes;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PokemonMod.EventHooks;

public static class InsertIntoCampaign
{
    public static void CampaignLoadPreset(ref string[] preset)
    {
        InsertNode(ref preset, 'b', 1, '€');
    }

    public static void SceneLoaded(Scene scene)
    {
        if (scene.name != "Campaign")
        {
            return;
        }

        var specialEvents = Object.FindObjectOfType<SpecialEventsSystem>();

        specialEvents.events = specialEvents.events.AddRangeToArray([
            RewardNodeEvent(
                PokeMart.Name,
                2,
                new Vector2Int(0, 1),
                new Vector2Int(2, 2)),
        ]);
    }

    private static SpecialEventsSystem.Event RewardNodeEvent(string nodeTypeName, int minimumTier, Vector2Int amountRangePerTier, Vector2Int amountRangePerRun)
    {
        return new SpecialEventsSystem.Event
        {
            nodeType = Mod.TryGet<CampaignNodeType>(nodeTypeName),
            replaceNodeTypes = ["CampaignNodeReward"],
            minTier = minimumTier,
            perTier = amountRangePerTier,
            perRun = amountRangePerRun,
        };
    }

    private static void InsertNode(ref string[] preset, char afterLetter, int targetAmount, char newLetter)
    {
        for (var i = 0; i < preset[0].Length; i++)
        {
            if (preset[0][i] != afterLetter)
            {
                continue;
            }

            if (--targetAmount != 0)
            {
                continue;
            }

            preset[0] = preset[0].Insert(i + 1, newLetter.ToString());
            for (var j = 1; j < preset.Length; j++)
            {
                preset[j] = preset[j].Insert(i + 1, preset[j][i].ToString());
            }

            break;
        }
    }
}