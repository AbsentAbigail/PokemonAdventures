using System.Collections;

namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectInstantApplyToFrontEnemy : StatusEffectInstantApplyEffect
{
    public override IEnumerator Process()
    {
        var applyTo = GetTarget();
        if (applyTo != null)
        {
            yield return Apply(applyTo);
        }
        
        yield return Remove();
    }

    private Entity GetTarget()
    {
        foreach (var rowContainer in applier.containers)
        {
            var enemiesInRow = applier.GetEnemiesInRow(References.Battle.GetRowIndex(rowContainer));
            var i = 0;
            while (enemiesInRow != null && enemiesInRow.Count > i)
            {
                var enemy = enemiesInRow[i];
                if (enemy.alive)
                {
                    return enemy;
                }
                i++;
            }
        }
        
        return null;
    }

    private IEnumerator Apply(Entity applyTo)
    {
        var amount = scriptableAmount ? scriptableAmount.Get(target) : GetAmount();
        if (amount > 0)
        {
            yield return StatusEffectSystem.Apply(applyTo, applier, effectToApply, amount);
        }
    }
}