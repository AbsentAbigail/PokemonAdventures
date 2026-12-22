using System.Collections;

namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectInstantApplyEffectNoZero : StatusEffectInstantApplyEffect
{
    public override IEnumerator Process()
    {
        var amount = scriptableAmount ? scriptableAmount.Get(target) : GetAmount();
        if (amount > 0)
        {
            yield return StatusEffectSystem.Apply(target, applier, effectToApply, amount);
        }
        yield return Remove();
    }
}