using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PokemonMod.GameSystems;

// Code taken from Pokefrost https://github.com/JoshArroyoPersonal/WildfrostMods/blob/master/Pokefrost/PickupRoutine.cs
public class ExtraRewardSystem : GameSystem
{
    private static ExtraRewardSystem _instance;

    private static GameObject _objectGroup;
    private static GameObject _gameObject;
    private static ChooseNewCardSequence _sequence;
    private readonly List<Reward> _queue = [];

    private static bool Active => _instance._queue.Count != 0;

    public void OnEnable()
    {
        _instance = this;
        Events.OnSceneChanged += OnSceneChanged;
    }

    public void OnDisable()
    {
        Events.OnSceneChanged -= OnSceneChanged;
    }

    public static void Queue(Reward reward)
    {
        _instance._queue.Add(reward);
    }

    public void OnSceneChanged(Scene scene)
    {
        switch (scene.name)
        {
            case "Battle" or "Town" or "CharacterSelect":
                _queue.Clear();
                break;
            case "MapNew" when Active:
                ActionQueue.Stack(new ActionSequence(RunMultiple()));
                break;
        }
    }

    public void Create()
    {
        if (_objectGroup != null)
        {
            return;
        }
        
        _objectGroup = new GameObject("SelectCardRoutine");
        _objectGroup.SetActive(false);
        _objectGroup.transform.SetParent(GameObject.Find("Canvas/Padding/HUD/DeckpackLayout").transform.parent.GetChild(0));
        _objectGroup.transform.SetAsFirstSibling();

        var background = new GameObject("Box");
        background.AddComponent<Image>();
        background.transform.SetParent(_objectGroup.transform, false);

        background.GetComponent<RectTransform>().sizeDelta = new Vector2(30,15);
        background.GetComponent<Image>().color = new Color(0, 0, 0, 0.8f);

        _gameObject = new GameObject("SelectCard");
        _gameObject.transform.SetParent(_objectGroup.transform);
        _gameObject.transform.Translate(new Vector3(0, 1f, 0));
        
        var rect = _gameObject.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(7, 2);
        
        var cc =  _gameObject.AddComponent<CardControllerSelectCard>();
        cc.owner = References.Player;
        cc.unHoverEvent = new UnityEventEntity();
        cc.hoverEvent = new UnityEventEntity();
        cc.pressEvent = new UnityEventEntity();
        cc.pressEvent.AddListener(Select);
        
        var container = _gameObject.AddComponent<CardHand>();
        container.fanCircleAngleAddCurve = new AnimationCurve();
        container.staticAngleAdd = true;
        container.holder = _gameObject.GetComponent<RectTransform>();
        container.onAdd = new UnityEventEntity();
        container.onRemove = new UnityEventEntity();
        container.AssignController(cc);
        container.SetSize(5, 0.889f);
        var cs = _gameObject.AddComponent<CardSelector>();
        cs.character = References.Player;
        cs.selectEvent = new UnityEventEntity();

        var deadObject = new GameObject("DeadObject");
        deadObject.SetActive(false);

        _sequence = _objectGroup.AddComponent<ChooseNewCardSequence>();
        _sequence.cardContainer = container;
        _sequence.cardSelector = cs;
        _sequence.cardController = cc;
        _sequence.background = background.GetComponent<RectTransform>();
        _sequence.cardGroupLayout = _gameObject;
    }

    private static IEnumerator AddRandomCards(Reward reward)
    {
        var hand = _gameObject.GetComponent<CardHand>();
        
        hand.Clear();
        var cards = reward.Cards.Select(Mod.GetCard).ToList();

        var clump = new Routine.Clump();
        var amount = reward.Amount;
        
        foreach (var card in cards.InRandomOrder())
        {
            var item = CardManager.Get(card.Clone(), _gameObject.GetComponent<CardController>(), References.Player, false, true);
            clump.Add(item.UpdateData());
            _gameObject.GetComponent<CardContainer>().Add(item.entity);
            if (--amount <= 0)
            {
                break;
            }
        }
        
        yield return clump.WaitForEnd();
        _gameObject.GetComponent<CardContainer>().TweenChildPositions();
    }

    private IEnumerator RunMultiple()
    {
        for(var i = _queue.Count - 1; i >= 0; i--)
        {
            Create();
            yield return AddRandomCards(_queue[i]);
            yield return Run(_queue[i].Title);
        }
        
        _gameObject.SetActive(false);
        _queue.Clear();
    }

    private static IEnumerator Run(string title)
    {
        _gameObject.SetActive(true);
        _sequence.cardController.Enable();
        _sequence.promptEnd = _gameObject.GetComponent<CardHand>().entities.Count == 0;
        
        CinemaBarSystem.In();
        CinemaBarSystem.SetSortingLayer("UI2");
        CinemaBarSystem.Top.SetPrompt(title, "Select");

        var hide = Campaign.instance.StartCoroutine(HideInDeckView());
        yield return _objectGroup.GetComponent<ChooseNewCardSequence>().Run();
        var hand = _gameObject.GetComponent<CardHand>();
        
        CinemaBarSystem.Clear();
        CinemaBarSystem.Out();
        hand.Clear();
        Campaign.instance.StopCoroutine(hide);
    }

    // ReSharper disable Unity.PerformanceAnalysis
    // Will be stopped when sequence ends
    private static IEnumerator HideInDeckView()
    {
        var gameObject = GameObject.Find("Canvas/Padding/PlayerDisplay/DeckDisplay");
        while (true)
        {
            yield return new WaitUntil(() => gameObject.activeSelf);
            yield return new WaitForSeconds(0.1f);
            _objectGroup.SetActive(false);
            yield return new WaitUntil(() => !gameObject.activeSelf);
            _objectGroup.SetActive(true);
        }
        // ReSharper disable once IteratorNeverReturns
    }

    private static void Select(Entity entity)
    {
        References.PlayerData.inventory.deck.Add(entity.data);
        _sequence.cardController.Disable();
        entity.RemoveFromContainers();
        _sequence.cardSelector.MoveCardToDeck(entity);
        _sequence.promptEnd = true;
        Events.InvokeEntityChosen(entity);
    }

    public struct Reward
    {
        public string Title;
        public int Amount;
        public string[] Cards;
    }
}