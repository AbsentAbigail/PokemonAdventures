using System.Collections;

namespace PokemonMod.StatusEffectImplementations;

internal class StatusEffectMagicBounce : StatusEffectApplyX
{
    public override void Init()
    {
        PostApplyStatus += Check;
    }

    public override bool RunPostApplyStatusEvent(StatusEffectApply apply)
    {
        return apply.applier != target && apply.target == target && apply.effectData.IsNegativeStatusEffect();
    }

    private IEnumerator Check(StatusEffectApply apply)
    {
        yield return StatusEffectSystem.Apply(apply.applier, apply.applier, apply.effectData, apply.count);
        yield return Run(GetTargets(new Hit(apply.applier, target)), apply.count);
    }
}