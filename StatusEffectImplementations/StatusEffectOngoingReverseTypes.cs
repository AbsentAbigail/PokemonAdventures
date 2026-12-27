using System.Collections;

namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectOngoingReverseTypes : StatusEffectOngoing
{
    public override IEnumerator Add(int add)
    {
        Invert();
        yield break;
    }

    public override IEnumerator Remove(int remove)
    {
        Invert();
        yield break;
    }

    private void Invert()
    {
        foreach (var statusEffect in target.statusEffects)
        {
            if (statusEffect is not StatusEffectType typeEffect)
            {
                continue;
            }
            
            typeEffect.weaknessModifier *= -1;
            typeEffect.resistanceModifier *= -1;
            typeEffect.immunityModifier *= -1;
        }
    }
}