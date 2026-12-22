using System;
using System.Collections;
using System.Linq;

namespace PokemonMod.StatusEffectImplementations;

internal class StatusEffectInstantPermanentlyIncreaseStat : StatusEffectInstant
{
    public bool health;
    public bool damage;
    public bool counter = false;
    public string key;

    public override IEnumerator Process()
    {
        var deckCopy = References.PlayerData.inventory.deck.FirstOrDefault(card => card.id == target.data.id);
        if (health)
        {
            deckCopy?.hp += count;
            target.hp.current += count;
            target.hp.max += count;
        }
        if (damage)
        {
            deckCopy?.damage += count;
            target.damage.current += count;
        }
        if (counter)
        {
            deckCopy?.counter = Math.Max(1, deckCopy.counter - count);
            yield return new Hit(applier, target, 0)
            {
                countsAsHit = false, counterReduction = count,
            }.Process();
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