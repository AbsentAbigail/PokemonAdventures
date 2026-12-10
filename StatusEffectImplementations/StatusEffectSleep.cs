using System.Collections;
using PokemonMod.GameSystems;
using PokemonMod.Helpers;

namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectSleep : StatusEffectData
{
    private bool _primed;

    public override void Init()
    {
        PreTrigger += ReplaceTrigger;
        OnTurnEnd += CustomCountDown;
    }

    public override bool RunPreTriggerEvent(Trigger trigger)
    {
        return trigger.entity == target;
    }

    private IEnumerator ReplaceTrigger(Trigger trigger)
    {
        trigger.nullified = true;
        trigger.countsAsTrigger = false;
        trigger.type = "sleep";
        this.PlayApplyAnimation();
        yield return CustomTextPopupSystem.RunWithShake(target, Mod.GetLocalizedString("Sleep"), target.data.title);
        if (target.FindStatus("frenzy") is StatusEffectMultiHit frenzy)
        {
            frenzy.Cancel();
        }
    }

    public override bool RunTurnStartEvent(Entity entity)
    {
        if (!_primed && entity == target && Battle.IsOnBoard(entity))
        {
            _primed = true;
        }
        return false;
    }

    public override bool RunTurnEndEvent(Entity entity)
    {
        return entity == target && _primed;
    }

    private IEnumerator CustomCountDown(Entity entity)
    {
        var amount = 1;
        Events.InvokeStatusEffectCountDown(this, ref amount);
        if (amount == 0)
        {
            yield break;
        }

        yield return CountDown(entity, amount);
    }
}