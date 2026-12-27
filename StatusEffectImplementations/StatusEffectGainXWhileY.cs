using System.Collections;
using PokemonMod.Helpers;

namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectGainXWhileY : StatusEffectApplyX
{
    private int _currentBonus;

    public override void Init()
    {
        OnStack += Start;
        PreCardPlayed += Update;
        OnCardPlayed += Update;
        OnCardMove += Update;
    }

    private IEnumerator Update(Entity entity)
    {
        return Update(null, null);
    }

    private IEnumerator Update(Entity entity, Entity[] targets)
    {
        if (applyConstraints.AllApply(target))
        {
            yield return Apply();
        }
        else
        {
            yield return RemoveBonus();
        }
    }

    private IEnumerator Start(int stacks)
    {
        if (applyConstraints.AllApply(target))
        {
            ActionQueue.Add(new ActionSequence(Apply()));
        }
        yield break;
    }

    private IEnumerator Apply()
    {
        if (!Battle.instance)
        {
            yield break;
        }
        
        var amount = GetAmount();

        if (_currentBonus == amount)
        {
            yield break;
        }

        if (_currentBonus != 0)
        {
            yield return RemoveBonus();
        }

        yield return Run([target], amount);
        _currentBonus = amount;
    }

    private IEnumerator RemoveBonus()
    {
        if (_currentBonus == 0)
        {
            yield break;
        }

        var status = target.FindStatus(effectToApply);
        if (status == null)
        {
            yield break;
        }

        yield return status.RemoveStacks(_currentBonus, false);
        _currentBonus = 0;
    }

    public override object GetMidBattleData()
    {
        return _currentBonus;
    }

    public override void RestoreMidBattleData(object data)
    {
        if (data is not int currentBuff)
        {
            return;
        }

        _currentBonus = currentBuff;
    }
}