using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Dead;
using PokemonMod.GameSystems;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;
using WildfrostHopeMod.Utils;

namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectRevive : StatusEffectData
{
    public LocalizedString title;
    public bool maxRevive;

    private CardContainer _cardContainer;
    private GameObject _gameObject;
    private GameObject _objectGroup;

    private Entity _selected;
    private CardPocketSequence _sequence;

    public override void Init()
    {
        OnCardPlayed += Played;
    }

    public override bool RunCardPlayedEvent(Entity entity, Entity[] targets)
    {
        return target.enabled && entity == target;
    }

    private IEnumerator Played(Entity entity, Entity[] targets)
    {
        _sequence = FindObjectOfType<CardPocketSequence>(true);
        var cc = (CardControllerSelectCard)_sequence.cardController;
        cc.pressEvent.AddListener(ChooseCard);
        cc.canPress = true;

        var button = _sequence.backButton.GetComponentInChildren<Button>();
        button.onClick.AddListener(Return);


        var container = GetCardContainer();
        FillCardContainer();
        foreach (var containerEntity in container)
        {
            yield return containerEntity.GetCard()!.UpdateData();

            if (maxRevive)
            {
                continue;
            }
            
            containerEntity.damage.current = Mathf.CeilToInt(containerEntity.damage.current * 0.5f);
            containerEntity.hp.current = Mathf.CeilToInt(containerEntity.hp.current * 0.5f);
        }

        CinemaBarSystem.In();
        CinemaBarSystem.SetSortingLayer("UI2");
        if (!title.IsEmpty)
        {
            CinemaBarSystem.Top.SetPrompt(title.GetLocalizedString(), "Select");
        }
        _sequence.AddCards(container);
        yield return _sequence.Run();

        if (_selected)
        {
            yield return OnSelect();
            _selected = null;
        }

        _cardContainer?.ClearAndDestroyAllImmediately();

        cc.canPress = false;
        cc.pressEvent.RemoveListener(ChooseCard);
        button.onClick.RemoveListener(Return);

        CinemaBarSystem.Clear();
        CinemaBarSystem.Out();
    }

    private void Return()
    {
        target.owner.freeAction = true;
        var actionToRemove = ActionQueue.GetActions().FirstOrDefault(action =>
            action is ActionReduceUses reduceUses && reduceUses.entity == target);
        ActionQueue.Remove(actionToRemove);
        ActionQueue.Add(new ActionMove(target, target.preContainers));
    }

    private void ChooseCard(Entity entity)
    {
        _selected = entity;
        _sequence.promptEnd = true;

        var deckCopy = References.PlayerData.inventory.deck.FirstOrDefault(card => card.id == entity.data.id);
        if (deckCopy)
        {
            deckCopy.injuries.Clear();
            var injurySystem = FindObjectOfType<InjurySystem>();
            injurySystem.injuredThisBattle.Remove(deckCopy);
        }
        var tracker = FindObjectOfType<ReviveSystem>();
        tracker.DestroyedCards.RemoveWhere(card => card.id == entity.data.id);
    }

    private IEnumerator OnSelect()
    {
        Events.InvokeCardDraw(1);
        yield return Sequences.CardMove(_selected, [References.Player.handContainer]);
        References.Player.handContainer.TweenChildPositions();
        Events.InvokeCardDrawEnd();
        _selected.flipper.FlipUp();
        yield return Sequences.WaitForAnimationEnd(_selected);
        yield return new ActionRunEnableEvent(_selected).Run();
        _selected.display.hover.enabled = true;
    }

    private CardContainer GetCardContainer()
    {
        _objectGroup = new GameObject("SelectCardRoutine");
        _objectGroup.SetActive(false);
        _objectGroup.transform.SetParent(GameObject.Find("Canvas/Padding/HUD/DeckpackLayout").transform.parent.GetChild(0));
        _objectGroup.transform.SetAsFirstSibling();

        _gameObject = new GameObject("SelectCard");
        var rect = _gameObject.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(7, 2);

        _cardContainer = CreateCardGrid(_objectGroup.transform, rect);

        _cardContainer.AssignController(Battle.instance.playerCardController);

        return _cardContainer;
    }

    private void FillCardContainer()
    {
        var tracker = FindObjectOfType<ReviveSystem>();
        foreach (var cardData in InPettyRandomOrder(tracker.DestroyedCards))
        {
            var card = CardManager.Get(cardData, Battle.instance.playerCardController, References.Player,
                true,
                true);
            var entity = card.entity;
            _cardContainer.Add(entity);
        }
    }

    // Random Order from Pokefrost StatusEffectChangeData
    private static IOrderedEnumerable<T> InPettyRandomOrder<T>(IEnumerable<T> source)
    {
        return source.OrderBy(_ => PettyRandom.Range(0f, 1f));
    }

    // Card Grid Code by Phan
    private static CardContainerGrid CreateCardGrid(Transform parent, RectTransform bounds = null)
    {
        return CreateCardGrid(parent, new Vector2(2.25f, 3.375f), 5, bounds);
    }

    private static CardContainerGrid CreateCardGrid(Transform parent, Vector2 cellSize, int columnCount,
        RectTransform bounds = null)
    {
        var gridObj = new GameObject("CardGrid", typeof(RectTransform), typeof(CardContainerGrid));
        gridObj.transform.SetParent(bounds ?? parent);
        gridObj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

        var grid = gridObj.GetComponent<CardContainerGrid>();
        grid.holder = grid.GetComponent<RectTransform>();
        grid.onAdd = new UnityEventEntity(); // Fix null reference
        grid.onAdd.AddListener(entity =>
            entity.flipper.FlipUp()); // Flip up card when it's time (without waiting for others)
        grid.onRemove = new UnityEventEntity(); // Fix null reference

        grid.cellSize = cellSize;
        grid.columnCount = columnCount;

        AddScrollers(gridObj); // No click-and-drag. That needs Scroll View
        var scroller = gridObj.GetOrAdd<Scroller>();
        scroller.bounds = bounds; // Change scroller.bounds here if it only scrolls partially

        return grid;
    }

    /// <summary>
    ///     Generic way to make scrollable. Click-and-drag uses ScrollView
    /// </summary>
    /// <param name="parentObject"></param>
    private static void AddScrollers(GameObject parentObject)
    {
        var scroller = parentObject.GetOrAdd<Scroller>(); // Scroll with mouse
        parentObject.GetOrAdd<ScrollToNavigation>().scroller = scroller; // Scroll with controllers
        parentObject.GetOrAdd<TouchScroller>().scroller = scroller; // Scroll with touchscreen
    }
}