using System.Collections;
using System.Linq;
using PokemonMod.GameSystems;
using UnityEngine;

namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectInstantNom : StatusEffectInstant
{
    public TraitData berryTrait;
    
    public override IEnumerator Process()
    {
        if (!applier || !applier.alive || !target || !target.alive)
        {
            yield return Remove();
            yield break;
        }

        LeanTween.move(target.gameObject, applier.gameObject.transform, 0.2f);
        const float scale = 0.35f;
        LeanTween.scale(target.gameObject, new Vector3(scale, scale, 0f), 0f);
        
        yield return new WaitForSeconds(0.1f);
        
        if (target.traits.Any(trait => trait.data.name == berryTrait.name))
        {
            yield return NomBerry();
        }
        else
        {
            yield return new WaitForSeconds(0.2f);
            if (NoTargetTextSystem.instance is { } noTargetTextSystem)
            {
                var shakeDuration = noTargetTextSystem.shakeDurationRange.Random();
                target.curveAnimator.Move(noTargetTextSystem.shakeAmount.WithX(noTargetTextSystem.shakeAmount.x.WithRandomSign()), noTargetTextSystem.shakeCurve, duration: shakeDuration);
            }
            yield return new WaitForSeconds(0.3f);
            yield return Eat();
        }
        
        yield return Remove();
    }

    private IEnumerator NomBerry()
    {
        (target.statusEffects.FirstOrDefault(effect => effect is StatusEffectFreeAction) as StatusEffectFreeAction)?.hasEffect = false;
        
        var trigger = new Trigger(target, applier, "Basic", [applier]);
        
        yield return ActionQueue.instance.Run(new ActionProcessTrigger(trigger));
        yield return ActionQueue.instance.Run(new ActionReduceUses(target));
        
        yield return new WaitForSeconds(0.1f);
    }

    private IEnumerator Eat()
    {
        GainHealth();
        GainAttack();
        
        var scrap = target.FindStatus("Scrap");
        if (scrap)
        {
            yield return StatusEffectSystem.Apply(applier, target, scrap, scrap.count);
        }
        
        target.forceKill = DeathType.Eaten;
    }

    public void GainHealth()
    {
        applier.hp.current += target.hp.current;
        applier.hp.max += target.hp.max;
    }

    public void GainAttack()
    {
        applier.damage.current += target.damage.current;
        applier.damage.max += target.damage.max;
    }

}