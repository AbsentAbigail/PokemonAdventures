using System.Collections;
using PokemonMod.Variables;
using UnityEngine;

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
        if (References.PlayerData.inventory.deck.Contains(target))
        {
            inDeck = true;
            References.PlayerData.inventory.deck.Add(cardData);
        }
        else
        {
            References.PlayerData.inventory.reserve.Add(cardData);
        }
        CardScriptDestroyCard.RemoveFromDeck(target);

        var card = CardManager.Get(cardData, FindObjectOfType<CardControllerDeck>(), References.Player, inPlay: false, isPlayerCard: true);

        References.instance.StartCoroutine(Animation(target, card, inDeck));
    }

    // Copied from Pokefrosts CardScriptCopy
    // ReSharper disable Unity.PerformanceAnalysis
    private static IEnumerator Animation(CardData original, Card card, bool inDeck)
    {
        yield return new WaitForSeconds(1f);

        yield return card.UpdateData();

        var deckDisplaySequence = FindObjectOfType<DeckDisplaySequence>();
        if (deckDisplaySequence is null)
        {
            yield break;
        }

        DestroyEntity(original);
        var entity = card.entity;
        (inDeck ? deckDisplaySequence.activeCardsGroup : deckDisplaySequence.reserveCardsGroup).GetGrid(card).Add(entity);
        deckDisplaySequence.UpdatePositions();
    }

    private static void DestroyEntity(CardData target)
    {
        foreach (var entity in FindObjectsOfType<Entity>())
        {
            if (entity.data != target)
            {
                continue;
            }
            
            entity.RemoveFromContainers();
            entity.display.GetCanvas().sortingLayerName = "Inspect";
            CardManager.ReturnToPool((Card)entity.display);
        }
    }
}