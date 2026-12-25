using System.Collections;
using System.Linq;
using PokemonMod.Helpers;

namespace PokemonMod.StatusEffectImplementations;

internal class StatusEffectWhenHitRestoreHealthInstead : StatusEffectApplyX
{
    public TargetConstraint[] attackerConstraint;
    
    public override void Init()
    {
        OnHit += Check;
    }

    public override bool RunHitEvent(Hit hit)
    {
        if (hit.target != target)
        {
            return false;
        }
        if (!(hit.countsAsHit && hit.BasicHit && hit.canRetaliate))
        {
            return false;
        }
        if (attackerConstraint.Any() && hit.attacker is null)
        {
            return false;
        }
        return attackerConstraint.AllApply(hit.attacker);
    }

    private IEnumerator Check(Hit hit)
    {
        if (!effectToApply)
        {
            hit.damage = -hit.damage;
            yield break;
        }
        
        yield return Run(GetTargets(hit), hit.damage);
        hit.damage = 0;
    }
}