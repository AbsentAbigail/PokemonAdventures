using System.Collections;
using System.Linq;

namespace PokemonMod.StatusEffectImplementations;

internal class StatusEffectInstantPermanentlyAddEffect : StatusEffectInstant
{
    public StatusEffectData ongoingIncrease;
    public string key;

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
        if (!key.IsNullOrEmpty())
        {
            var customData = 0;
            deckCopy?.TryGetCustomData(key, out customData, 0);
            deckCopy?.SetCustomData(key, customData + count);
            target.data.SetCustomData(key, customData + count);
        }

        yield return Remove();
    }
}