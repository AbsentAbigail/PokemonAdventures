using System.Collections;

namespace PokemonMod.StatusEffectImplementations;

internal class StatusEffectMetronome : StatusEffectData
{
    private int _currentBuff;
    
    public override void Init()
    {
        OnCardPlayed += CardPlayed;
    }

    public override bool RunCardPlayedEvent(Entity entity, Entity[] targets)
    {
        return entity.data.cardType.item;
    }

    private IEnumerator CardPlayed(Entity entity, Entity[] targets)
    {
        if (entity == target)
        {
            var amount = GetAmount();
            _currentBuff += amount;
            target.tempDamage += amount;
        }
        else
        {
            target.tempDamage -= _currentBuff;
            _currentBuff = 0;
        }
        if (References.Player.handContainer.Contains(target))
        {
            target.curveAnimator.Ping();
        }
        target.PromptUpdate();
        yield break;
    }
    
    public override object GetMidBattleData()
    {
        return _currentBuff;
    }

    public override void RestoreMidBattleData(object data)
    {
        if (data is not int currentBuff)
        {
            return;
        }
        
        _currentBuff = currentBuff;
        target.tempDamage += currentBuff;
    }
}