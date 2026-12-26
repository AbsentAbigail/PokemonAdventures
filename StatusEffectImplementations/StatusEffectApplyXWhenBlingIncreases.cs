using UnityEngine;

namespace PokemonMod.StatusEffectImplementations;

internal class StatusEffectApplyXWhenBlingIncreases : StatusEffectApplyX
{
    public override void Init()
    {
        Events.OnDropGold += Check;
    }

    private void OnDestroy()
    {
        Events.OnDropGold -= Check;
    }

    private void Check(int amount, string source, Character owner, Vector3 position)
    {
        if (!(Battle.instance && Battle.IsOnBoard(target)))
        {
            return;
        }
         
        ActionQueue.Add(new ActionSequence(Run(GetTargets(), amount)));
    }
}