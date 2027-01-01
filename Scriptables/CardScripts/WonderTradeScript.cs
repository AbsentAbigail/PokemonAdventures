using System.Collections;
using System.Linq;
using PokemonMod.Helpers;
using PokemonMod.Variables;
using UnityEngine;
using UnityEngine.UI;

namespace PokemonMod.Scriptables.CardScripts;

public class WonderTradeScript : CardScript
{
    public override void Run(CardData target)
    {
        string[] pool =
        [
            .. CardPools.GetFullPool(CardPools.BabyKey),
            .. CardPools.GetFullPool(CardPools.LegendaryKey),
        ];
        var cardData = Mod.GetCard(pool.RandomItem()).Clone();

        var inDeck = false;
        var inventory = References.PlayerData.inventory; 
        if (inventory.deck.Contains(target))
        {
            inDeck = true;
            inventory.deck.Insert(inventory.deck.IndexOf(target), cardData);
        }
        else
        {
            inventory.reserve.Insert(inventory.reserve.IndexOf(target), cardData);
        }
        CardScriptDestroyCard.RemoveFromDeck(target);

        var card = CardManager.Get(cardData, null, References.Player, false, true);
        References.instance.StartCoroutine(Animation(target, card, inDeck));
    }

    // Copied from Pokefrosts CardScriptCopy
    // ReSharper disable Unity.PerformanceAnalysis
    private static IEnumerator Animation(CardData target, Card newCard, bool inDeck)
    {
        CinemaBarSystem.In();
        CinemaBarSystem.SetSortingLayer("UI2");
        PauseMenu.Block();
        
        var deckDisplaySequence = FindObjectOfType<DeckDisplaySequence>();
        if (deckDisplaySequence is null)
        {
            yield break;
        }

        var scrollBlockObject = new GameObject("Scroll Block");
        scrollBlockObject.transform.SetParent(deckDisplaySequence.gameObject.transform);
        scrollBlockObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0f); // 0 alpha
        

        // Wait for card to return to its position
        yield return new WaitForSeconds(1.7f);
        
        var original = FindObjectsOfType<Entity>().FirstOrDefault(entity => entity.data == target);
        var list = (inDeck ? deckDisplaySequence.activeCardsGroup : deckDisplaySequence.reserveCardsGroup).GetGrid(newCard);
        list.Insert(list.IndexOf(original), newCard.entity);

        var position = original!.gameObject.transform.position;
        VFXHelper.VFX.TryPlayEffect("trade", position, Vector3.one);
        var cardSize = newCard.transform.localScale;
        newCard.hover.controller = deckDisplaySequence.cardController;
        yield return newCard.UpdateData();
        LeanTween.scale(newCard.gameObject, Vector3.zero, 0f);
        LeanTween.move(newCard.gameObject, position, 0f);
        original.flipper.FlipDown();
        LeanTween.scale(original.gameObject, Vector3.zero, 0.5f);
        yield return new WaitForSeconds(2f);
        LeanTween.scale(newCard.gameObject, cardSize, 0.5f);
        newCard.entity.flipper.FlipDownInstant();
        newCard.entity.flipper.FlipUp();
        yield return new WaitForSeconds(0.5f);

        CardScriptDestroyCard.RemoveFromDeck(target);
        original.RemoveFromContainers();
        original.display.GetCanvas().sortingLayerName = "Inspect";
        CardManager.ReturnToPool(original.gameObject.GetComponent<Card>());
        
        deckDisplaySequence.UpdatePositions();
        
        scrollBlockObject.SetActive(false);
        PauseMenu.Unblock();
        CinemaBarSystem.Out();
    }
}