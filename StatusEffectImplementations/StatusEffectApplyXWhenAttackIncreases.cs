namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectApplyXWhenAttackIncreases : StatusEffectApplyX
{
    public override void Init()
    {
        Events.OnEntityDisplayUpdated += EntityDisplayUpdated;
    }

    public void OnDestroy()
    {
        Events.OnEntityDisplayUpdated -= EntityDisplayUpdated;
    }

    private int _lastDamage;

    public override bool RunStackEvent(int stacks)
    {
        _lastDamage = target.damage.current;
        return base.RunStackEvent(stacks);
    }

    private void EntityDisplayUpdated(Entity entity)
    {
        if (entity != target || !Battle.IsOnBoard(target))
        {
            return;
        }
        var currentDamage = entity.damage.current;
        if (currentDamage == _lastDamage)
        {
            return;
        }
        
        var difference = currentDamage - _lastDamage;
        _lastDamage = currentDamage;
        
        if (difference < 0)
        {
            return;
        }
        
        ActionQueue.Add(new ActionSequence(Run(GetTargets(), difference)), true);
    }
    
    public override object GetMidBattleData()
    {
        return _lastDamage;
    }

    public override void RestoreMidBattleData(object data)
    {
        if (data is not int lastDamage)
        {
            return;
        }

        _lastDamage = lastDamage;
    }
}