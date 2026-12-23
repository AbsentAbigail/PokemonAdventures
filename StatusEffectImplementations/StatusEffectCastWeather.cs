using System.Collections;
using System.Linq;

namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectCastWeather : StatusEffectSummon
{
    public StatusEffectData increaseHealthEffect;
    public StatusEffectData intensityEffect;
    public int healthIncreaseBase = 5;

    public override void Init()
    {
        OnCardPlayed += CardPlayed;
    }

    private new IEnumerator CardPlayed(Entity entity, Entity[] targets)
    {
        var weather = Battle.GetCardsOnBoard().FirstOrDefault(ally => ally.data.name == summonCard.name);

        if (!weather)
        {
            yield return NewWeather();
            yield break;
        }

        var intensity = weather.statusEffects.FirstOrDefault(status => status.name == intensityEffect.name)?.count ?? 0;

        var hit = new Hit(target, weather, 0);
        hit.AddStatusEffect(intensityEffect, GetAmount());
        hit.AddStatusEffect(increaseHealthEffect, healthIncreaseBase - intensity);
        yield return hit.Process();
        weather.display.promptUpdateDescription = true;
        weather.PromptUpdate();
    }

    private IEnumerator NewWeather()
    {
        var originalCard = summonCard;
        summonCard = summonCard.Clone();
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

        summonCard = originalCard;
    }

    private IEnumerator TrySummon()
    {
        if (Battle.IsOnBoard(target))
        {
            yield return TrySummonOnBoard();
        }
        else
        {
            var slots = Battle.instance.GetSlots(target.owner);
            var emptySlot = slots.FirstOrDefault(slot => slot.Empty);
            if (emptySlot)
            {
                yield return Summon(emptySlot, target.display.hover.controller, target);
            }
            else if (NoTargetTextSystem.Exists())
            {
                yield return NoTargetTextSystem.Run(target, NoTargetType.NoSpaceToSummon);
            }
        }
        yield return null;
    }

    private IEnumerator TrySummonOnBoard()
    {
        if (StatusEffectInstantSummon.CanSummonInFrontOf(target, out var container, out var shoveData))
        {
            if (shoveData != null)
            {
                yield return ShoveSystem.DoShove(shoveData, true);
            }
            yield return Summon(container, target.display.hover.controller, target);
        }
        else if (NoTargetTextSystem.Exists())
        {
            yield return NoTargetTextSystem.Run(target, NoTargetType.NoSpaceToSummon);
        }
    }
}