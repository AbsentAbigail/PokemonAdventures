using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectInstantCastWeather : StatusEffectInstantSummon
{
    public StatusEffectData increaseHealthEffect;
    public StatusEffectData intensityEffect;
    public int healthIncreaseBase = 5;

    public override IEnumerator Process()
    {
        var weather = Battle.GetCardsOnBoard().FirstOrDefault(ally => ally.data.name == targetSummon.summonCard.name);

        if (!weather)
        {
            yield return NewWeather();
            yield return Remove();
            yield break;
        }

        var intensity = weather.statusEffects.FirstOrDefault(status => status.name == intensityEffect.name)?.count ?? 0;

        var hit = new Hit(applier, weather, 0);
        hit.AddStatusEffect(intensityEffect, GetAmount());
        hit.AddStatusEffect(increaseHealthEffect, healthIncreaseBase - intensity);
        yield return hit.Process();
        weather.display.promptUpdateDescription = true;
        weather.PromptUpdate();

        yield return Remove();
    }

    private IEnumerator NewWeather()
    {
        if (targetSummon.toSummon == null)
        {
            var list = new HashSet<CardContainer>();
            list.AddRange(target.actualContainers);
            if (list.Count > 0 && list.ToArray().RandomItem() is CardSlot cardSlot)
            {
                targetSummon.toSummon =
                [
                    cardSlot,
                ];
            }
        }

        var originalData = targetSummon.summonCard;
        targetSummon.summonCard = targetSummon.summonCard.Clone();
        var summonCard = targetSummon.summonCard;
        var intensity = summonCard.startWithEffects.FirstOrDefault(status => status.data.name == intensityEffect.name);

        if (intensity != null)
        {
            intensity.count = GetAmount();
        }
        else
        {
            summonCard.startWithEffects =
            [
                .. summonCard.startWithEffects,
                new CardData.StatusEffectStacks(intensityEffect, GetAmount()),
            ];
        }

        target.curveAnimator.Ping();
        yield return TrySummon();

        targetSummon.summonCard = originalData;
    }
    
    private new IEnumerator TrySummon()
    {
        if (CanSummon(out var container, out var shoveData))
        {
            if (shoveData != null)
            {
                yield return ShoveSystem.DoShove(shoveData, true);
            }
            var amount = GetAmount();
            yield return targetSummon.Summon(container, applier.display.hover.controller, applier, withEffects, amount);
        }
        else if (NoTargetTextSystem.Exists())
        {
            yield return NoTargetTextSystem.Run(target, NoTargetType.NoSpaceToSummon);
        }
        yield return null;
    }
}