using System.Collections;
using PokemonMod.GameSystems;
using PokemonMod.Helpers;
using Random = UnityEngine.Random;

namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectParalysis : StatusEffectData
{
    private bool _primed;

    public override void Init()
    {
        Events.OnEntityCountDown += Paralysis;
        OnTurnEnd += CustomCountDown;
    }

    private void OnDestroy()
    {
        Events.OnEntityCountDown -= Paralysis;
    }

    private void Paralysis(Entity entity, ref int countdownAmount)
    {
        if (entity != target)
        {
            return;
        }

        if (Random.Range(0, 2) != 0)
        {
            return;
        }

        ActionQueue.Add(new ActionSequence(Animate()));
        countdownAmount = 0;
    }

    private IEnumerator Animate()
    {
        this.PlayApplyAnimation();
        yield return CustomTextPopupSystem.RunWithShake(target, Mod.GetLocalizedString("Paralysed"), target.data.title);
        yield return Sequences.WaitForAnimationEnd(target);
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