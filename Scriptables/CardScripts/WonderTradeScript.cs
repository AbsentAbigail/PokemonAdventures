using System.Collections;
using PokemonMod.Variables;

namespace PokemonMod.Scriptables.CardScripts;

public class WonderTradeScript : CardScript
{
    private static CardControllerDeck _cardController;

    public override void Run(CardData target)
    {
        _cardController = FindObjectOfType<CardControllerDeck>();

        string[] pool =
        [
            .. CardPools.GetFullPool(CardPools.BabyKey),
            .. CardPools.GetFullPool(CardPools.LegendaryKey),
        ];
        var cardData = Mod.GetCard(pool.RandomItem());

        if (References.PlayerData.inventory.deck.Contains(target))
        {
            References.PlayerData.inventory.deck.Add(cardData);
        }
        else
        {
            References.PlayerData.inventory.reserve.Add(cardData);
        }

        CardScriptDestroyCard.RemoveFromDeck(target);
        CardScriptDestroyCard.DestroyEntities(target);

        var card = CardManager.Get(cardData, _cardController, References.Player,
            false,
            true);
        References.instance.StartCoroutine(Animation(card));
    }

    // Copied from Pokefrosts CardScriptCopy
    // ReSharper disable Unity.PerformanceAnalysis
    private static IEnumerator Animation(Card card)
    {
        yield return card.UpdateData();

        var deckDisplaySequence = FindObjectOfType<DeckDisplaySequence>();
        if (deckDisplaySequence is null)
        {
            yield break;
        }

        if (References.PlayerData.inventory.deck.Contains(card.entity.data))
        {
            deckDisplaySequence.activeCardsGroup.GetGrid(card).Add(card.entity);
        }
        else
        {
            deckDisplaySequence.reserveCardsGroup.GetGrid(card).Add(card.entity);
        }

        deckDisplaySequence.UpdatePositions();
    }
}