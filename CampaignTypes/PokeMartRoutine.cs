using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using PokemonMod.Builders.Cards.Items;
using PokemonMod.Builders.Keywords;
using PokemonMod.Helpers;
using PokemonMod.Patches;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Pokeball = PokemonMod.Builders.Cards.Items.Pokeball;

namespace PokemonMod.CampaignTypes;

public class PokeMartRoutine : EventRoutine
{
    public CardControllerSelectCard cardController;
    public CardSelector cardSelector;
    public ShopRoutine.Container[] containers;
    public ShopPriceManager priceManager;
    public UpgradeSlot pokeballUpgradeSlot;
    public GameObject pokeballUpgradeObject;
    public UpgradeSlot potionUpgradeSlot;
    public GameObject potionUpgradeObject;
    public GameObject backButton;

    public ShopItem currentHover;
    public bool promptEnd;
    public bool promptUpgradePokeball;
    public bool promptUpgradePotion;
    
    private Upgrade _nextPokeball;
    private Upgrade _nextPotion;

    public void OnEnable()
    {
        Events.OnEntityHover += EntityHover;
        Events.OnEntityUnHover += EntityUnHover;
    }

    public void OnDisable()
    {
        Events.OnEntityHover -= EntityHover;
        Events.OnEntityUnHover -= EntityUnHover;
    }

    public void End()
    {
        promptEnd = true;
    }

    public void EntityHover(Entity entity)
    {
        var component = entity.GetComponent<ShopItem>();
        if (component == null)
        {
            return;
        }
        Hover(component);
    }

    public void EntityUnHover(Entity entity)
    {
        var component = entity.GetComponent<ShopItem>();
        if (component == null)
        {
            return;
        }
        UnHover(component);
    }

    public void Hover(ShopItem item)
    {
        if (currentHover)
        {
            UnHover(currentHover);
        }
        currentHover = item;
        if (player.entity.display is CharacterDisplay display && display.goldDisplay && priceManager.Get(item))
        {
            var price = item.GetPrice();
            if (price <= player.data.inventory.gold)
            {
                display.goldDisplay.ShowChange(-price);
            }
        }
        Events.InvokeShopItemHover(item);
    }

    public void UnHover(ShopItem item)
    {
        if (!(currentHover == item))
        {
            return;
        }
        currentHover = null;
        if (player.entity.display is CharacterDisplay display && display.goldDisplay)
        {
            display.goldDisplay.HideChange();
        }
        Events.InvokeShopItemUnHover(item);
    }

    public override IEnumerator Run()
    {
        yield return OpenRoutine();

        cardController.owner = player;
        cardController.pressEvent.AddListener(TryBuy);
        cardSelector.character = player;

        while (!promptEnd)
        {
            if (promptUpgradePokeball)
            {
                yield return UpgradePokeballRoutine();
            }
            else if (promptUpgradePotion)
            {
                yield return UpgradePotionRoutine();
            }

            yield return null;
        }

        promptEnd = false;
        cardController.pressEvent.RemoveListener(TryBuy);

        if (player.entity.display is CharacterDisplay display && display.goldDisplay)
        {
            display.goldDisplay.HideChange();
        }
    }

    private IEnumerator OpenRoutine()
    {
        SfxSystem.OneShot("event:/sfx/location/shop/visit");
        var valueOrDefault = (int)data.GetValueOrDefault("openCount", 0);
        if (valueOrDefault <= 0)
        {
            foreach (var container in containers)
            {
                foreach (var entity in container.container)
                {
                    Events.InvokeEntityOffered(entity);
                }
            }
        }
        data["openCount"] = valueOrDefault + 1;
        yield return new WaitForSeconds(0.5f);
    }

    public override IEnumerator Populate()
    {
        yield return UnPopulate();
        
        var shopData = data.Get<Data>("shopData");
        var entities = new List<Entity>();
        var containerArray = containers;
        
        foreach (var container in containerArray)
        {
            var categoryItems = shopData.Items.FindAll(item => item.category == container.category);
            container.container.SetSize(categoryItems.Count, container.cardScale);
            var cardContainer = container.container;

            cardContainer.owner = player;

            foreach (var item in categoryItems)
            {
                var cardDataClone = AddressableLoader.GetCardDataClone(item.cardDataName);

                var card = CardManager.Get(cardDataClone, cardController, player, false, true);
                yield return card.UpdateData();

                var entity = card.entity;
                cardContainer.Add(entity);
                entities.Add(entity);

                var target = card.entity.gameObject.AddComponent<ShopItem>();
                priceManager.Add(target, container.pricePosition).SetPrice(item.price, item.priceFactor);
            }
            foreach (var entity in cardContainer)
            {
                var entityTransform = entity.transform;
                entityTransform.localPosition = cardContainer.GetChildPosition(entity);
                entityTransform.localScale = cardContainer.GetChildScale(entity);
                entityTransform.localEulerAngles = cardContainer.GetChildRotation(entity);
            }
        }
        
        foreach (var item in shopData.Items.Where(item => item.purchased))
        {
            var entity = entities.Find(a => a.data.name == item.cardDataName);
            if (!entity)
            {
                continue;
            }

            priceManager.Remove(entity.GetComponent<ShopItem>());
            entity.RemoveFromContainers();
            CardManager.ReturnToPool(entity);
        }

        if (_nextPokeball.UpgradeTo.IsNullOrEmpty())
        {
            _nextPokeball = SetPokeballUpgrade();
            _nextPotion = SetPotionUpgrades();
        }

        if (!_nextPokeball.Consumed)
        {
            var pokeballShopItem = pokeballUpgradeObject.AddComponent<ShopItem>();
            var pokeballPrice = priceManager.Add(pokeballShopItem, ShopPrice.Position.Top);
            pokeballPrice.SetPrice(_nextPokeball.Price);
            var pokeballPriceText = pokeballPrice.gameObject.FindObject("Price Text");
            pokeballPriceText.transform.SetScaleX(1f);
            pokeballPriceText.transform.SetScaleY(1f);

            pokeballUpgradeSlot.pop.keywords = [Mod.GetKeyword(_nextPokeball.KeywordName)];
            pokeballUpgradeSlot.image.sprite = Mod.GetCard(_nextPokeball.UpgradeTo).mainSprite;
        }
        if (!_nextPotion.Consumed)
        {
            var potionShopItem = potionUpgradeObject.AddComponent<ShopItem>();
            var potionPrice = priceManager.Add(potionShopItem, ShopPrice.Position.Top);
            potionPrice.SetPrice(_nextPotion.Price);
            var potionPriceText = potionPrice.gameObject.FindObject("Price Text");
            potionPriceText.transform.SetScaleX(1f);
            potionPriceText.transform.SetScaleY(1f);
            potionUpgradeSlot.pop.keywords = [Mod.GetKeyword(_nextPotion.KeywordName)];
            potionUpgradeSlot.image.sprite = Mod.GetCard(_nextPotion.UpgradeTo).mainSprite;
        }

        backButton.GetComponentInChildren<Button>().onClick.SetPersistentListenerState(0, UnityEventCallState.Off);
        backButton.GetComponentInChildren<Button>().onClick.AddListener(Leave);
        AddUpgradeEvents();
    }

    private IEnumerator UnPopulate()
    {
        var entityList = new List<Entity>();
        
        foreach (var container in containers)
        {
            entityList.AddRange(container.container);
            container.container.Clear();
        }
        
        foreach (var entity in entityList)
        {
            CardManager.ReturnToPool(entity);
        }
        
        priceManager.Clear();
        yield return null;
    }

    public void TryBuy(Entity entity)
    {
        if (Deckpack.IsOpen)
        {
            return;
        }
        
        var component = entity.GetComponent<ShopItem>();
        if (component == null)
        {
            return;
        }
        
        var price = component.GetPrice();
        var goldDiff = player.data.inventory.gold.Value - price;
        
        if (goldDiff < 0)
        {
            SfxSystem.OneShot("event:/sfx/ui/deny");
            return;
        }

        SfxSystem.OneShot("event:/sfx/location/shop/buying");
        priceManager.Remove(component);
        player.SpendGold(price);
        cardSelector.TakeCard(entity);
        data.Get<Data>("shopData").Items.Find(a => a.cardDataName == entity.data.name).purchased = true;
        Events.InvokeShopItemPurchase(component);
    }

    private void TryUpgradePokeball(BaseEventData eventData)
    {
        if (Deckpack.IsOpen || eventData is PointerEventData pointerEventData && pointerEventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        if (_nextPokeball.Consumed)
        {
            return;
        }

        var item = pokeballUpgradeObject.GetComponent<ShopItem>();
        var goldDiff = player.data.inventory.gold.Value - item.GetPrice();
        if (goldDiff >= 0)
        {
            if (!pokeballUpgradeSlot.CanRun())
            {
                return;
            }
            promptUpgradePokeball = true;
        }
        else
        {
            SfxSystem.OneShot("event:/sfx/ui/deny");
        }
    }

    private IEnumerator UpgradePokeballRoutine()
    {
        pokeballUpgradeSlot.image.enabled = false;
        promptUpgradePokeball = false;
        SfxSystem.OneShot("event:/sfx/location/shop/buying");
        cardController.enabled = false;
        potionUpgradeSlot.enabled = false;
        pokeballUpgradeSlot.enabled = false;
        var item = pokeballUpgradeObject.GetComponent<ShopItem>();
        priceManager.Remove(item);
        player.SpendGold(item.GetPrice());
        yield return pokeballUpgradeSlot.Run();

        if (_nextPokeball.UpgradeFrom == null)
        {
            yield return AddCard(_nextPokeball, pokeballUpgradeObject);
        }
        else
        {
            yield return Replace(_nextPokeball, pokeballUpgradeObject);
        }
        
        cardController.enabled = true;
        _nextPokeball.Consumed = true;
        if (!_nextPotion.Consumed)
        {
            potionUpgradeSlot.enabled = true;
        }
    }

    private void TryUpgradePotion(BaseEventData eventData)
    {
        if (Deckpack.IsOpen || eventData is PointerEventData pointerEventData && pointerEventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        if (_nextPotion.Consumed)
        {
            return;
        }

        var item = potionUpgradeObject.GetComponent<ShopItem>();
        var goldDiff = player.data.inventory.gold.Value - item.GetPrice();
        if (goldDiff >= 0)
        {
            if (!potionUpgradeSlot.CanRun())
            {
                return;
            }
            promptUpgradePotion = true;
        }
        else
        {
            SfxSystem.OneShot("event:/sfx/ui/deny");
        }
    }

    private IEnumerator UpgradePotionRoutine()
    {
        potionUpgradeSlot.image.enabled = false;
        promptUpgradePotion = false;
        SfxSystem.OneShot("event:/sfx/location/shop/buying");
        cardController.enabled = false;
        potionUpgradeSlot.enabled = false;
        pokeballUpgradeSlot.enabled = false;
        var item = potionUpgradeObject.GetComponent<ShopItem>();
        priceManager.Remove(item);
        player.SpendGold(item.GetPrice());
        yield return potionUpgradeSlot.Run();

        if (_nextPotion.UpgradeFrom == null)
        {
            yield return AddCard(_nextPotion, potionUpgradeObject);
        }
        else
        {
            yield return Replace(_nextPotion, potionUpgradeObject);
        }
        
        cardController.enabled = true;
        _nextPotion.Consumed = true;
        if (!_nextPokeball.Consumed)
        {
            pokeballUpgradeSlot.enabled = true;
        }
    }

    private IEnumerator AddCard(Upgrade upgrade, GameObject locationParent)
    {
        var deck = References.PlayerData.inventory.deck;
        var upgradedCardData = Mod.GetCard(upgrade.UpgradeTo);
        var upgradedCard = upgradedCardData.Clone();

        deck.Add(upgradedCard);
        yield return MoveCardToDeck(upgradedCard, locationParent);
    }

    private IEnumerator MoveCardToDeck(CardData cardData, GameObject locationParent)
    {
        var entity = CreateEntity(cardData);
        yield return entity.display.UpdateData();
        LeanTween.moveLocal(entity.gameObject, locationParent.transform.position, 0);
        entity.flipper.FlipDownInstant();
        entity.flipper.FlipUp();
        yield return new WaitForSeconds(0.3f);

        Events.InvokeEntityEnterBackpack(entity);
        entity.display.hover?.Disable();
        yield return AssetLoader.Lookup<CardAnimation>("CardAnimations", "FlyToBackpack").Routine(entity);
    }

    private const float RadiusLength = 4f;
    private const float AngleIncrement = (float)(Math.PI * 2 / 6);

    private IEnumerator Replace(Upgrade upgrade, GameObject locationParent)
    {
        var upgradedCardData = Mod.GetCard(upgrade.UpgradeTo);
        var deck = References.PlayerData.inventory.deck;

        var clump = new Routine.Clump();

        var toRemove = References.PlayerData.inventory.deck.Where(deckCard => deckCard.name == upgrade.UpgradeFrom).ToList();

        var index = 0;
        var position = locationParent.transform.position;
        foreach (var deckCard in toRemove)
        {
            var upgradedCard = upgradedCardData.Clone();

            HandleUpgrades(deckCard, upgradedCard);
            AdjustStats(deckCard, upgradedCard);

            var cardIndex = deck.IndexOf(deckCard);
            if (!deck.Remove(deckCard))
            {
                continue;
            }

            deck.Insert(cardIndex, upgradedCard);
            clump.Add(AnimateTransform(deckCard, upgradedCard, position));
            
            position.x = (float)(RadiusLength * Math.Cos(AngleIncrement * index + Math.PI) + locationParent.transform.position.x);
            position.y = (float)(RadiusLength * Math.Sin(AngleIncrement * index + Math.PI) + locationParent.transform.position.y);
            index++;
        }
        
        yield return clump.WaitForEnd();
    }

    private IEnumerator AnimateTransform(CardData originalCard, CardData newCard, Vector2 position)
    {
        var originalEntity = CreateEntity(originalCard);
        yield return originalEntity.display.UpdateData();
        originalEntity.display.hover?.Disable();
        var newEntity = CreateEntity(newCard);
        yield return newEntity.display.UpdateData();
        newEntity.display.hover?.Disable();

        // Spawn cards
        LeanTween.moveLocal(originalEntity.gameObject, position, 0);
        LeanTween.moveLocal(newEntity.gameObject, position, 0);
        originalEntity.flipper.FlipDownInstant();
        newEntity.flipper.FlipDownInstant();
        LeanTween.scale(newEntity.gameObject, Vector3.zero, 0);
        yield return new WaitForSeconds(0.1f);

        originalEntity.flipper.FlipUp();
        yield return new WaitForSeconds(0.5f);

        // Flip down original
        originalEntity.flipper.FlipDown();
        yield return new WaitForSeconds(0.4f);

        // Replace card
        LeanTween.scale(newEntity.gameObject, Vector3.one * 0.7f, 0);
        LeanTween.scale(originalEntity.gameObject, Vector3.zero, 0);
        newEntity.flipper.FlipUp();
        yield return new WaitForSeconds(0.85f);

        // Add to deck
        Events.InvokeEntityEnterBackpack(newEntity);
        yield return AssetLoader.Lookup<CardAnimation>("CardAnimations", "FlyToBackpack").Routine(newEntity);
    }

    private Entity CreateEntity(CardData cardData)
    {
        var card = CardManager.Get(cardData, null, null, false, true);
        card.transform.localScale = Vector3.one * 0.85f;
        card.transform.SetParent(transform);
        return card.entity;
    }

    private static void HandleUpgrades(CardData deckCard, CardData upgradedCard)
    {
        foreach (var cardUpgradeData in deckCard.upgrades)
        {
            if (cardUpgradeData.type == CardUpgradeData.Type.Crown || cardUpgradeData.CanAssign(upgradedCard))
            {
                cardUpgradeData.Clone().Assign(upgradedCard);
            }
            else
            {
                References.PlayerData.inventory.upgrades.Add(cardUpgradeData.Clone());
            }
        }
    }
    
    private static void AdjustStats(CardData deckCard, CardData upgradedCard)
    {
        var originalCard = Mod.GetCard(deckCard.name);

        deckCard.hp -= GetCharmChange(deckCard, CardUpgradeDataPatches.ChangeHpKey);
        deckCard.damage -= GetCharmChange(deckCard, CardUpgradeDataPatches.ChangeDamageKey);

        var permanentEffectBoost = deckCard.startWithEffects.FirstOrDefault(status => status.data is StatusEffectOngoingEffects);
        if (permanentEffectBoost != null)
        {
            upgradedCard.startWithEffects = CardData.StatusEffectStacks.Stack(
                upgradedCard.startWithEffects,
                [permanentEffectBoost.Clone()]
            );
        }

        var healthDiff = deckCard.hp - originalCard.hp;
        var damageDiff = deckCard.damage - originalCard.damage;
        var counterDiff = deckCard.counter - originalCard.counter;

        if (upgradedCard.hasHealth)
        {
            upgradedCard.hp = Math.Max(1, upgradedCard.hp + healthDiff);
        }

        if (upgradedCard.hasAttack)
        {
            upgradedCard.damage += damageDiff;
        }

        if (upgradedCard.counter > 0)
        {
            upgradedCard.counter = Math.Max(1, upgradedCard.counter + counterDiff);
        }
    }

    private static int GetCharmChange(CardData card, string key)
    {
        if (card.GetCustomDataOrNull(key) is int value)
        {
            return value;
        }
        return 0;
    }

    private static Upgrade SetPokeballUpgrade()
    {
        var deck = References.PlayerData.inventory.deck;
        if (deck.Any(card => card.name == Mod.PrefixGuid(GreatBall.Name)))
        {
            return new Upgrade
            {
                Price = 80, UpgradeFrom = Mod.PrefixGuid(GreatBall.Name), UpgradeTo = Mod.PrefixGuid(UltraBall.Name), KeywordName = UltraBallUpgrade.Name,
            };
        }

        if (deck.Any(card => card.name == Mod.PrefixGuid(Pokeball.Name)))
        {
            return new Upgrade
            {
                Price = 40, UpgradeFrom = Mod.PrefixGuid(Pokeball.Name), UpgradeTo = Mod.PrefixGuid(GreatBall.Name), KeywordName = GreatBallUpgrade.Name,
            };
        }

        return new Upgrade
        {
            Price = 0, UpgradeFrom = null, UpgradeTo = Mod.PrefixGuid(Pokeball.Name), KeywordName = FreePokeball.Name,
        };
    }

    private static Upgrade SetPotionUpgrades()
    {
        var deck = References.PlayerData.inventory.deck;
        if (deck.Any(card => card.name == Mod.PrefixGuid(SuperPotion.Name)))
        {
            return new Upgrade
            {
                Price = 80, UpgradeFrom = Mod.PrefixGuid(SuperPotion.Name), UpgradeTo = Mod.PrefixGuid(HyperPotion.Name), KeywordName = HyperPotionUpgrade.Name,
            };
        }

        if (deck.Any(card => card.name == Mod.PrefixGuid(Potion.Name)))
        {
            return new Upgrade
            {
                Price = 40, UpgradeFrom = Mod.PrefixGuid(Potion.Name), UpgradeTo = Mod.PrefixGuid(SuperPotion.Name), KeywordName = SuperPotionUpgrade.Name,
            };
        }

        return new Upgrade
        {
            Price = 0, UpgradeFrom = null, UpgradeTo = Mod.PrefixGuid(Potion.Name), KeywordName = FreePotion.Name,
        };
    }

    private void AddUpgradeEvents()
    {
        var eventTriggerPokeball = pokeballUpgradeObject.AddComponent<EventTrigger>();

        var pokeballOnHoverEvent = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerEnter,
        };
        pokeballOnHoverEvent.callback.AddListener(_ => { pokeballUpgradeSlot.Hover(); });
        eventTriggerPokeball.triggers.Add(pokeballOnHoverEvent);

        var pokeballOnUnHoverEvent = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerExit,
        };
        pokeballOnUnHoverEvent.callback.AddListener(_ => { pokeballUpgradeSlot.UnHover(); });
        eventTriggerPokeball.triggers.Add(pokeballOnUnHoverEvent);

        var pokeballOnPressEvent = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerClick,
        };
        pokeballOnPressEvent.callback.AddListener(TryUpgradePokeball);
        eventTriggerPokeball.triggers.Add(pokeballOnPressEvent);


        var eventTriggerPotion = potionUpgradeObject.AddComponent<EventTrigger>();

        var potionOnHoverEvent = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerEnter,
        };
        potionOnHoverEvent.callback.AddListener(_ => { potionUpgradeSlot.Hover(); });
        eventTriggerPotion.triggers.Add(potionOnHoverEvent);

        var potionOnUnHoverEvent = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerExit,
        };
        potionOnUnHoverEvent.callback.AddListener(_ => { potionUpgradeSlot.UnHover(); });
        eventTriggerPotion.triggers.Add(potionOnUnHoverEvent);

        var potionOnPressEvent = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerClick,
        };
        potionOnPressEvent.callback.AddListener(TryUpgradePotion);
        eventTriggerPotion.triggers.Add(potionOnPressEvent);
    }

    private void Leave()
    {
        promptEnd = true;
    }

    private struct Upgrade
    {
        public string UpgradeFrom;
        public string UpgradeTo;
        public int Price;
        public bool Consumed;
        public string KeywordName;
    }

    public class Data : ICloneable
    {
        public List<ShopRoutine.Item> Items = [];
        private int _openCount;

        public object Clone()
        {
            return new Data
            {
                Items = Items.Select(a => (ShopRoutine.Item)a.Clone()).ToList(),
                _openCount = _openCount,
            };
        }
    }
}