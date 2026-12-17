using System;
using System.Collections;
using System.Linq;

namespace PokemonMod.StatusEffectImplementations;

internal class StatusEffectInstantPermanentlyIncreaseStat : StatusEffectInstant
{
    public bool health;
    public bool damage;
    public bool counter = false;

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

        yield return Remove();
    }
}