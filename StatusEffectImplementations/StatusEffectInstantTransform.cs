using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectInstantTransform : StatusEffectInstantSummon
{
    public StatusEffectData substituteEffect;

    private static CardContainer ReserveContainer => References.Player.reserveContainer;

    private static bool _inUse;

    public override IEnumerator Process()
    {
        if (!applier.alive || !target.alive)
        {
            yield break;
        }

        while (_inUse)
        {
            yield return null;
        }
        _inUse = true;

        var summonLocalisedString = Mod.GetLocalizedString("SummonTransform");
        FindObjectOfType<BattleLogSystem>()?.Log(summonLocalisedString, BattleLogType.Buff, BattleLogSystem.GetBattleEntity(applier), BattleLogSystem.GetBattleEntity(target));

        var summonTo = applier.containers[0];
        
        yield return CreateCopy(summonTo, target, entity => toSummon = entity);

        var hit = new Hit(applier, toSummon, 0)
        {
            countsAsHit = false, canRetaliate = false,
        }; 
        hit.AddStatusEffect(substituteEffect, 1);
        yield return hit.Process();
        
        toSummon.data.SetCustomData(StatusEffectSubstitute.Key, applier.data.id);
        toSummon.data.SetCustomData(StatusEffectSubstitute.TransformKey, true);
        
        applier.curveAnimator.Ping();
        applier.flipper.FlipDown();
        toSummon.flipper.FlipDownInstant();

        yield return MoveToReserveSequence();
        yield return TrySummon(summonTo);
        yield return new WaitForSeconds(0.3f);
        toSummon.flipper.FlipUp();
        toSummon.curveAnimator.Ping();

        _inUse = false;
        yield return Remove();
    }

    private IEnumerator MoveToReserveSequence()
    {
        applier.flipper.FlipDown();
        const float animationTime = 0.4f;
        applier.RemoveFromContainers();
        ReserveContainer.Add(applier);
        LeanTween.scale(applier.gameObject, Vector2.zero, animationTime).setEaseInBack();
        yield return Sequences.Wait(animationTime);
        ReserveContainer.SetChildPosition(applier);
        foreach (var container in applier.preContainers)
        {
            container.TweenChildPositions();
        }
    }

    private IEnumerator CreateCopy(CardContainer container, Entity toCopy, UnityAction<Entity> onComplete)
    {
        buildingToSummon = true;
        var card = targetSummon.CreateCardCopy(target.data, container, applier.display.hover.controller);
        card.entity.data.forceTitle = "Ditto :)";
        card.entity.startingEffectsApplied = true;
        yield return card.UpdateData();
        yield return targetSummon.CopyStatsAndEffects(card.entity, toCopy);
        buildingToSummon = false;
        onComplete?.Invoke(card ? card.entity : null);
    }

    private IEnumerator TrySummon(CardContainer container)
    {
        if (container.Count < container.max)
        {
            yield return targetSummon.SummonPreMade(toSummon, container, applier.display.hover.controller, applier, withEffects, 1);
        }
        else
        {
            if (ShoveSystem.CanShove(container.GetTop(), target, out var shoveData))
            {
                yield return ShoveSystem.DoShove(shoveData, true);
                yield return targetSummon.SummonPreMade(toSummon, container, applier.display.hover.controller, applier, withEffects, 1);
            }
            else if (NoTargetTextSystem.Exists())
            {
                yield return NoTargetTextSystem.Run(target, NoTargetType.NoSpaceToSummon);
            }
        }
        
        yield return null;
    }
}