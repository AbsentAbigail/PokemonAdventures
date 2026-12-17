using System.Collections;
using System.Linq;

namespace PokemonMod.StatusEffectImplementations;

internal class StatusEffectInstantPermanentlyIncreaseEffects : StatusEffectInstant
{
    public StatusEffectData ongoingIncrease;

    public override IEnumerator Process()
    {
        yield return StatusEffectSystem.Apply(target, applier, ongoingIncrease, count);

        var deckCopy = References.PlayerData.inventory.deck.FirstOrDefault(card => card.id == target.data.id);
        if (deckCopy != null)
        {
            deckCopy.startWithEffects = CardData.StatusEffectStacks.Stack(
                deckCopy.startWithEffects,
                [new CardData.StatusEffectStacks(ongoingIncrease, count)]
            );
        }

        yield return Remove();
    }
}