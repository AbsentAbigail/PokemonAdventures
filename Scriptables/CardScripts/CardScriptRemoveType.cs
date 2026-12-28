using System.Collections.Generic;
using PokemonMod.StatusEffectImplementations;
using PokemonMod.Variables;

namespace PokemonMod.Scriptables.CardScripts;

public class CardScriptRemoveType : CardScript
{
    public string[] typesToRemove;
    public string defaultType = Types.Typeless.Name;

    public override void Run(CardData target)
    {
        var hasType = false;
        List<CardData.StatusEffectStacks> toRemove = [];
        foreach (var effect in target.startWithEffects)
        {
            if (typesToRemove.Contains(effect.data.type))
            {
                toRemove.Add(effect);
            }
            else if (effect.data is StatusEffectType)
            {
                hasType = true;
            }
        }
        var newList = target.startWithEffects.ToList();
        newList.RemoveMany(toRemove);
        target.startWithEffects = newList.ToArray();

        if (!hasType)
        {
            target.startWithEffects =
            [
                Mod.SStack(defaultType),
                .. target.startWithEffects,
            ];
        }
    }
}