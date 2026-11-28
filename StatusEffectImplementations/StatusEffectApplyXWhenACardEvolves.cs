namespace PokemonMod.StatusEffectImplementations;

internal class StatusEffectApplyXWhenACardEvolves : StatusEffectApplyX
{
    public override void Init()
    {
        StatusEffectInstantEvolve.OnEvolve += OnEvolution;
    }

    private void OnDestroy()
    {
        StatusEffectInstantEvolve.OnEvolve -= OnEvolution;
    }

    private void OnEvolution(Entity entity)
    {
        ActionQueue.Add(new ActionSequence(Run(GetTargets(new Hit(null, entity)))));
    }
}