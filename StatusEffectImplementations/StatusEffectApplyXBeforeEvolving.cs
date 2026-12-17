using System.Collections;

namespace PokemonMod.StatusEffectImplementations;

internal class StatusEffectApplyXBeforeEvolving : StatusEffectApplyX
{
    public override void Init()
    {
        StatusEffectInstantEvolve.OnPreEvolve += OnEvolution;
    }

    private void OnDestroy()
    {
        StatusEffectInstantEvolve.OnPreEvolve -= OnEvolution;
    }

    private IEnumerator OnEvolution(Entity entity)
    {
        if (entity != target)
        {
            yield break;
        }

        yield return Run(GetTargets(new Hit(null, entity)));
    }
}