using System.Collections;
using System.Collections.Generic;
using System.Linq;
using PokemonMod.Variables;
using UnityEngine;

namespace PokemonMod.CampaignTypes;

public class CampaignNodeTypePokeMart : CampaignNodeTypeEvent
{
    public Vector2 priceFactorRange = new(0.8f, 1.2f);
    public const string Key = "PokeMart";
    public static readonly Dictionary<string, GameObject> Prefabs = [];

    public override IEnumerator SetUp(CampaignNode node)
    {
        yield return null;

        var data = new PokeMartRoutine.Data();

        var offeredItems = CardPools.PullFromPool(CardPools.PokeMartItemKey, 2).Select(Mod.GetCard);
        foreach (var card in offeredItems)
        {
            var obj = new ShopRoutine.Item("item", card, 0, priceFactorRange.Random());
            data.Items.Add(obj);
        }

        var offeredUnit = Mod.GetCard(CardPools.PullFromPool(CardPools.PokeMartUnitKey));
        var item = new ShopRoutine.Item("unit", offeredUnit, 0, priceFactorRange.Random());
        data.Items.Add(item);

        node.data = [];
        node.data["shopData"] = data;
    }

    public override IEnumerator Populate(CampaignNode node)
    {
        var objectOfType = FindObjectOfType<PokeMartRoutine>();
        objectOfType.node = node;
        yield return objectOfType.Populate();
    }

    public override IEnumerator Run(CampaignNode node)
    {
        yield return Transition.To("Event");
        var gameObject = Instantiate(Prefabs[Key], FindObjectOfType<EventManager>(true).transform);
        gameObject.SetActive(true);
        var eventRoutine = gameObject.GetComponent<EventRoutine>();
        GameObject.Find("SnowfallFX").SetActive(false);
        Events.InvokeEventStart(node, eventRoutine);
        yield return Populate(node);
        Events.InvokeEventPopulated(eventRoutine);
        Transition.End();
        yield return eventRoutine.Run();
        yield return Transition.To("MapNew");
        Transition.End();
        yield return MapNew.CheckCompanionLimit();
    }

    //Called on the continue run screen. Returning true makes the run unable to continue.
    public override bool HasMissingData(CampaignNode node)
    {
        return node.data.Get<PokeMartRoutine.Data>("shopData").Items.Any(obj => MissingCardSystem.IsMissing(obj.cardDataName));
    }
}