using System.Collections;
using System.Collections.Generic;
using PokemonMod.Builders.Keywords;
using PokemonMod.CampaignTypes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;
// ReSharper disable Unity.PerformanceCriticalCodeInvocation

namespace PokemonMod.Helpers;

// Code taken from Pokefrost <https://github.com/JoshArroyoPersonal/WildfrostMods/blob/master/Pokefrost/UICollector.cs>
public static class UICollector
{
    private static readonly Dictionary<string, GameObject> Prefabs = [];
    private static GameObject _gameObject;

    public static IEnumerator CollectPrefabs()
    {
        if (_gameObject)
        {
            yield break;
        }

        _gameObject = new GameObject("UICollector");
        Object.DontDestroyOnLoad(_gameObject);
        _gameObject.SetActive(false);

        var box = new GameObject("Box");
        box.AddComponent<Image>();
        Prefabs.Add(box.name, box);
        box.transform.SetParent(_gameObject.transform, false);

        yield return new WaitUntil(() => SceneManager.Loaded.ContainsKey("Global"));
        var floatingText = Object.FindObjectOfType<FloatingTextManager>().CreatePrefab().gameObject;
        floatingText.name = "Text";
        Prefabs.Add(floatingText.name, floatingText);
        floatingText.transform.SetParent(_gameObject.transform, false);
        
        yield return new WaitUntil(() => SceneManager.Loaded.ContainsKey("Town"));
        var backButton = GameObject.Find("Canvas/SafeArea/Back Button").InstantiateKeepName();
        backButton.name = "BackButton";
        Prefabs.Add(backButton.name, backButton);
        backButton.transform.SetParent(_gameObject.transform, false);

        PokeMart();
    }

    public static GameObject PullPrefab(string key, string name, GameObject parent)
    {
        if (!Prefabs.ContainsKey(key))
        {
            LogHelper.Log($"Could not find a prefab with key {key}");
        }
        var prefab = Object.Instantiate(Prefabs[key], parent.transform);
        prefab.name = name;
        return prefab;
    }

    private static void PokeMart()
    {
        var controller = new GameObject("PokeMartEventManager");
        controller.SetActive(false);


        var cardController = controller.AddComponent<CardControllerSelectCard>();
        cardController.pressEvent = new UnityEventEntity();
        var cardSelector = controller.AddComponent<CardSelector>();
        cardSelector.selectEvent = new UnityEventEntity();


        var background = new GameObject("Background");
        background.SetActive(false);
        background.transform.SetParent(controller.transform, false);
        background.AddComponent<Image>().sprite = Mod.GetEventSprite("Shop inside");
        background.transform.localScale = new Vector3(0.3f, 0.3f, 0);
        // background.GetComponent<Image>().color = new Color(0.3f, 0.3f, 0.3f, 1f);


        var backButton = PullPrefab("BackButton", "BackButton", controller);
        backButton.transform.localPosition = new Vector3(-9.0912f, 0f, 0f);
        backButton.layer = LayerMask.NameToLayer("UI");


        var priceManagerObject = new GameObject("Price Manager");
        priceManagerObject.transform.SetParent(controller.transform, false);
        var priceManager = priceManagerObject.AddComponent<ShopPriceManager>();
        priceManager.positionProfiles =
        [
            new ShopPriceManager.PositionProfile
            {
                type = ShopPrice.Position.Top, offset = new Vector3(0f, -4f, 0f),
            },
            new ShopPriceManager.PositionProfile
            {
                type = ShopPrice.Position.Bottom, offset = new Vector3(0f, -2.5f, 0f),
            },
        ];
        var priceObject = new GameObject("Price");
        priceObject.SetActive(false);
        priceObject.transform.SetParent(priceManagerObject.transform, false);
        var price = priceObject.AddComponent<ShopPrice>();
        price.name = "Price";
        price.offset = new Vector3(0f, 2.7f, 0f);
        var priceLabel = PullPrefab("Text", "Price Text", priceObject);
        var image = priceLabel.AddComponent<Image>();
        image.sprite = Mod.GetEventSprite("PriceTag");
        image.color = new Color(0.2f, 0.2f, 0.2f, 0.7f);
        priceLabel.transform.SetScaleX(0.5f);
        priceLabel.transform.SetScaleY(0.5f);
        priceLabel.transform.Translate(0f, 0.35f, 0f);
        price.textAsset = priceLabel.GetComponentInChildren<TextMeshProUGUI>();
        image.rectTransform.SetSize(2.5f, 1.4f);
        priceManager.pricePrefab = price;


        var lane1 = new GameObject("CardLaneItems");
        lane1.SetActive(false);
        lane1.AddComponent<Image>();
        lane1.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
        var cardLaneItems = lane1.AddComponent<CardLane>();
        cardLaneItems.holder = lane1.GetComponent<RectTransform>();
        cardLaneItems.onAdd = new UnityEventEntity();
        lane1.transform.SetParent(controller.transform);
        lane1.transform.position = new Vector3(-2.6382f, -1.8f, 0f);
        lane1.transform.SetScaleX(0.7f);
        lane1.transform.SetScaleY(0.7f);
        cardLaneItems.gap = new Vector3(1f, 0f, 0f);


        var lane2 = new GameObject("CardLanePokemon");
        lane2.SetActive(false);
        lane2.AddComponent<Image>();
        lane2.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
        var cardLaneUnit = lane2.AddComponent<CardLane>();
        cardLaneUnit.holder = lane2.GetComponent<RectTransform>();
        cardLaneUnit.onAdd = new UnityEventEntity();
        lane2.transform.SetParent(controller.transform);
        lane2.transform.position = new Vector3(3.5164f, -1.8f, 0f);
        lane2.transform.SetScaleX(0.7f);
        lane2.transform.SetScaleY(0.7f);
        cardLaneUnit.gap = new Vector3(1f, 0f, 0f);


        var pokeballUpgrade = new GameObject("PokeballUpgrade");
        pokeballUpgrade.transform.SetParent(controller.transform, false);
        pokeballUpgrade.transform.position = new Vector3(-2.5647f, 2.6864f, 0f);
        pokeballUpgrade.transform.SetScaleX(0.03f);
        pokeballUpgrade.transform.SetScaleY(0.03f);
        pokeballUpgrade.SetActive(false);
        var pokeballUpgradeSlot = pokeballUpgrade.AddComponent<UpgradeSlot>();

        pokeballUpgradeSlot.pop = pokeballUpgrade.AddComponent<CardPopUpTarget>();
        pokeballUpgradeSlot.pop.keywords =
        [
            Mod.GetKeyword(Pokeball.Name),
        ];
        pokeballUpgradeSlot.image = pokeballUpgrade.AddComponent<Image>();
        pokeballUpgradeSlot.image.sprite = Mod.GetEventSprite("PokeballUpgrade");
        pokeballUpgradeSlot.soldSprite = Mod.GetEventSprite("PokeballUpgradeSold");


        var potionUpgrade = new GameObject("PotionUpgrade");
        potionUpgrade.transform.SetParent(controller.transform, false);
        potionUpgrade.transform.position = new Vector3(1.4483f, 2.6864f, 0f);
        potionUpgrade.transform.SetScaleX(0.03f);
        potionUpgrade.transform.SetScaleY(0.03f);
        potionUpgrade.SetActive(false);
        var potionUpgradeSlot = potionUpgrade.AddComponent<UpgradeSlot>();

        potionUpgradeSlot.pop = potionUpgrade.AddComponent<CardPopUpTarget>();
        potionUpgradeSlot.pop.keywords =
        [
        ];
        potionUpgradeSlot.image = potionUpgrade.AddComponent<Image>();
        potionUpgradeSlot.image.sprite = Mod.GetEventSprite("PotionUpgrade");
        potionUpgradeSlot.soldSprite = Mod.GetEventSprite("PotionUpgradeSold");


        var pokeMart = controller.AddComponent<PokeMartRoutine>();
        pokeMart.cardController = cardController;
        pokeMart.cardSelector = cardSelector;
        pokeMart.priceManager = priceManager;
        pokeMart.backButton = backButton;
        pokeMart.containers =
        [
            new ShopRoutine.Container
            {
                cardScale = 1f, category = "item", container = cardLaneItems, pricePosition = ShopPrice.Position.Bottom,
            },
            new ShopRoutine.Container
            {
                cardScale = 1f, category = "unit", container = cardLaneUnit, pricePosition = ShopPrice.Position.Bottom,
            },
        ];
        pokeMart.pokeballUpgradeObject = pokeballUpgrade;
        pokeMart.pokeballUpgradeSlot = pokeballUpgradeSlot;
        pokeMart.potionUpgradeObject = potionUpgrade;
        pokeMart.potionUpgradeSlot = potionUpgradeSlot;


        Object.DontDestroyOnLoad(controller);
        background.SetActive(true);
        backButton.SetActive(true);
        pokeballUpgrade.SetActive(true);
        potionUpgrade.SetActive(true);
        lane1.SetActive(true);
        lane2.SetActive(true);
        CampaignNodeTypePokeMart.Prefabs.Add(CampaignNodeTypePokeMart.Key, controller);
    }
}