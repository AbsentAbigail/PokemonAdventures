using System;
using System.Collections;

namespace PokemonMod.StatusEffectImplementations;

internal class StatusEffectInstantPermanentlyIncreaseStat : StatusEffectInstant
{
    public bool health;
    public bool damage;
    public bool counter = false;
    
    public override IEnumerator Process()
    {
        if (health)
        {
            target.data.hp += count;
            target.hp.current += count;
            target.hp.max += count;
        }
        if (damage)
        {
            target.data.damage += count;
            target.damage.current += count;
        }
        if (counter)
        {
            target.data.counter = Math.Max(1, target.data.counter - count);
            yield return new Hit(applier, target, 0)
            {
                countsAsHit = false,
                counterReduction = count,
            }.Process();
        }
        
        yield return Remove();
    }
}