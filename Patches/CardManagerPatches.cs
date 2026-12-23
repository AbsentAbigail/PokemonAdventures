using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using PokemonMod.CardFrames;
using PokemonMod.Helpers;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

namespace PokemonMod.Patches;

[HarmonyPatch]
internal class CardManagerPatches
{
    public static readonly Dictionary<string, string[]> FrameLists = new();
    public const string AncientKey = "Ancient";
    public const string LegendaryKey = "Legendary";

    //This method is the criteria for which cards get custom frames.
    private static bool TryGetSpecialFrame(CardData data, out string frame)
    {
        foreach (var framedCards in FrameLists.Where(framedCards => framedCards.Value.Contains(data.name)))
        {
            frame = framedCards.Key;
            return true;
        }
        
        frame = null;
        return false;
    }

    // Call this method in the Load() of your main mod class.
    // frameName: The name you will refer to your "CardType".
    // basePrefabName: The name of the CradType most similar to it (it will be copied)
    // dictionary: A dicitonary with the keys being Card elements and the replacement Sprites.
    //  - There are 4 keys that will be read: Frame, NameTag, Mask, FrameOutline
    //  - Not including a key will make the element default to the basePrefab
    // maxLevel: If the base CardType has multiple frame types (e.g. base, chiseled, golden), this number should match the highest index among them.
    //  - Item, Clunker, Friendly: 2 (default)
    //  - Leader, Enemy, Miniboss: 0 
    public static void AddCustomFrame(string frameName, string basePrefabName, Dictionary<string, Sprite> dictionary, int maxLevel = 2)
    {
        AddCustomFrame<CustomCardFrameSetter>(frameName, basePrefabName, dictionary, maxLevel);
    }

    //More general version
    public static void AddCustomFrame<T>(string frameName, string basePrefabName, Dictionary<string, Sprite> dictionary, int maxLevel = 2) where T: CustomCardFrameSetter
    {
        References.instance.StartCoroutine(AddFrameToPool<T>(frameName, basePrefabName, dictionary, maxLevel));
    }

    public static IEnumerator AddFrameToPool<T>(string frameName, string basePrefab, Dictionary<string, Sprite> dictionary, int maxLevel = 2) where T: CustomCardFrameSetter
    {
        var transform = CardManager.instance.transform;
        var friendly = Mod.GetCardType(basePrefab);
        var handle = Addressables.LoadAssetAsync<GameObject>(friendly.prefabRef);
        
        yield return new WaitUntil(() => handle.IsDone);
        
        for (var level = 0; level <= maxLevel; level++)
        {
            var dictionaryClone = new Dictionary<string, Sprite>(dictionary);
            var prefab = handle.Result.InstantiateKeepName();
            prefab.name = "(Card) " + frameName + level;
            var newSetter = prefab.AddComponent<T>();
            
            dictionaryClone["Frame"] = Mod.GetFrameSprite($"{frameName} Frame {level}");
            dictionaryClone["FrameOutline"] = Mod.GetFrameSprite($"{frameName} FrameOutline {level}");
            dictionaryClone["Mask"] = Mod.GetFrameSprite($"{frameName} Mask {level}");
            
            newSetter.Init(dictionaryClone, frameName);


            Object.DontDestroyOnLoad(prefab);
            var pool = new ObjectPool<Card>(
                createFunc: () => {
                    var gameObject = Object.Instantiate(prefab, CardManager.startPos, Quaternion.identity, transform);
                    gameObject.GetComponent<T>().Init(dictionaryClone, frameName);
                    gameObject.GetComponent<T>().CreateCallback();
                    return gameObject.GetComponent<Card>();
                },
                actionOnGet: card =>
                {
                    card.OnGetFromPool();
                    card.entity.OnGetFromPool();
                    card.transform.position = CardManager.startPos;
                    card.transform.localRotation = Quaternion.identity;
                    card.transform.localScale = Vector3.one;
                    card.GetComponent<T>().GetCallback();
                    card.gameObject.SetActive(value: true);
                },
                actionOnRelease: card =>
                {
                    card.transform.SetParent(transform);
                    card.OnReturnToPool();
                    card.entity.OnReturnToPool();
                    Events.InvokeCardPooled(card);
                    card.gameObject.SetActive(value: false);
                    card.GetComponent<T>().PoolCallback();
                },
                actionOnDestroy: card =>
                {
                    card.GetComponent<T>().DestroyCallback();
                    Object.Destroy(card.gameObject);
                },
                collectionCheck: false, 10, 20);
                CardManager.cardPools[frameName + level] = pool;
                
                prefab.SetActive(false);
            }

        LogHelper.Log($"Custom Card Frame: {frameName}");
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(CardManager), nameof(CardManager.Get))]
    private static bool PatchGet(CardData data, CardController controller, Character owner, bool inPlay, bool isPlayerCard, ref Card __result)
    {
        var num = isPlayerCard ? CardFramesSystem.GetFrameLevel(data.name) : 0;
        if (data == null)
        {
            return true;
        }

        if (!TryGetSpecialFrame(data, out var frame))
        {
            return true;
        }
        
        var card = CardManager.cardPools[$"{frame}{num}"].Get();
        card.frameLevel = num;
        card.entity.data = data;
        card.entity.inPlay = inPlay;
        card.hover.controller = controller;
        card.entity.owner = owner;
        card.frameSetter.GetComponent<CustomCardFrameSetter>().Load(num);
        Events.InvokeEntityCreated(card.entity);
        __result = card;
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(CardManager), nameof(CardManager.ReturnToPool), typeof(Entity), typeof(Card))]
    private static bool PatchReturnToPool(Entity entity, Card card, ref bool __result)
    {
        if (GameManager.End || entity.inCardPool)
        {
            return true;
        }

        var setter = card.GetComponent<CustomCardFrameSetter>();
        if (setter == null)
        {
            return true;
        }

        if (!entity.returnToPool)
        {
            Object.Destroy(entity.gameObject);
        }

        CardManager.cardPools[$"{setter.pool}{card.frameLevel}"].Release(card);
        __result = true;
        return false;
    }
}