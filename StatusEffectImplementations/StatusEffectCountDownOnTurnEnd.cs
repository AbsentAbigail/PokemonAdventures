using System.Collections;
using PokemonMod.Helpers;
using UnityEngine;

namespace PokemonMod.StatusEffectImplementations;

internal class StatusEffectCountDownOnTurnEnd : StatusEffectData
{
    public TargetConstraint[] applyConstraints;
    
    public override void Init()
    {
        OnTurn += Check;
    }

    public override bool RunTurnEvent(Entity entity)
    {
        return entity == target && applyConstraints.AllApply(entity);
    }

    private IEnumerator Check(Entity entity)
    {
        var amount = GetAmount();
        for (var i = 0; i < amount; i++)
        {
            yield return entity.curveAnimator.Ping();
            yield return new WaitForSeconds(0.1f);
            yield return CountdownUnit(entity);
        }
    }
    
    private static IEnumerator CountdownUnit(Entity entity)
    {
        yield return Battle.CardCountDown(entity);
        if (entity.counter.current > 0 || entity.counter.max <= 0 || entity.IsSnowed || !entity.owner.autoTriggerUnits)
        {
            yield break;
        }
        var action = new ActionTriggerByCounter(entity, entity);
        if (Events.CheckAction(action))
        {
            ActionQueue.Add(action);
            yield return ActionQueue.Wait();
        }
        entity.counter.current = entity.counter.max;
        entity.PromptUpdate();
    }
}