using System.Collections;
using System.Linq;
using UnityEngine;

namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectInstantCountUpStatus : StatusEffectInstant
{
    public string[] types;
    public bool negative;
    public bool positive;

    public bool queue;

    public override IEnumerator Process()
    {
        if (queue)
        {
            ActionQueue.Add(new ActionSequence(Run())
            {
                priority = eventPriority, note = "Count up status",
            });
        }
        else
        {
            yield return Run();
        }

        yield return Remove();
    }

    private IEnumerator Run()
    {
        var matchingStatus = target.statusEffects.Where(status =>
            status.isStatus && status.stackable &&
            (types.Length == 0 || types.Contains(status.type)) &&
            (positive != status.IsNegativeStatusEffect() ||
             negative == status.IsNegativeStatusEffect()));

        foreach (var status in matchingStatus.ToArray())
        {
            yield return CountUp(status);
        }
    }
    
    private IEnumerator CountUp(StatusEffectData status)
    {
        yield return StatusEffectSystem.Apply(target, status.applier, status, count);
        yield return new WaitForSeconds(0.1f);
    }
}