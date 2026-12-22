using System;

namespace PokemonMod.Scriptables.TargetConstraints;

public class TargetConstraintCustomData : TargetConstraint
{
    public Func<object, bool> CustomDataFunc;
    public string key;
    
    public override bool Check(Entity target)
    {
        return Check(target.data);
    }

    public override bool Check(CardData targetData)
    {
        return CustomDataFunc.Invoke(targetData.customData?.GetValueOrDefault(key, null)) != not;
    }
}