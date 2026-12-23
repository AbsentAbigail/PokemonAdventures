using System.Collections;
using UnityEngine;

namespace PokemonMod.StatusEffectImplementations;

internal class StatusEffectOngoingBlingDrop : StatusEffectOngoing
{
    public float factor = 36;
    
    public override IEnumerator Add(int add)
    {
        target.data.value += Mathf.RoundToInt(add * factor);
        yield break;
    }

    public override IEnumerator Remove(int remove)
    {
        target.data.value -= Mathf.RoundToInt(remove * factor);
        yield break;
    }
}