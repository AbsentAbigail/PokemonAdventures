using System.Collections;

namespace PokemonMod.StatusEffectImplementations;

internal class StatusEffectInstantPermanentlyIncreaseEffects : StatusEffectInstant
{
    public StatusEffectData ongoingIncrease;
    
    public override IEnumerator Process()
    {
        yield return StatusEffectSystem.Apply(target, applier, ongoingIncrease, count);
        target.data.startWithEffects = CardData.StatusEffectStacks.Stack(
            target.data.startWithEffects,
            [new CardData.StatusEffectStacks(ongoingIncrease, count)]
        );
        yield return Remove();
    }
}