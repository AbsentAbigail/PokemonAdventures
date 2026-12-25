using System;
using System.Linq;
using PokemonMod.StatusEffectImplementations;
using UnityEngine.Events;
using UnityEngine.Localization;

namespace PokemonMod.GameSystems;

public class TypeInteractionSystem : GameSystem
{
    public static event UnityAction<Hit> OnSuperEffectiveEvent;

    public static void InvokeSuperEffectiveEvent(Hit hit)
    {
        OnSuperEffectiveEvent?.Invoke(hit);
    }

    public static event UnityAction<Hit> OnResistEvent;

    public static void InvokeResistEvent(Hit hit)
    {
        OnResistEvent?.Invoke(hit);
    }

    private static LocalizedString _superEffectiveText;
    private static LocalizedString _resistText;
    private static LocalizedString _immuneText;

    public void OnEnable()
    {
        _superEffectiveText = Mod.GetLocalizedString("SuperEffectiveLog");
        _resistText = Mod.GetLocalizedString("ResistedLog");
        _immuneText = Mod.GetLocalizedString("ImmuneLog");
    }

    // Prefix Patched Hit.Process()
    public static void Check(Hit hit)
    {
        if (!(hit.Offensive && hit.BasicHit && hit.canRetaliate))
        {
            return;
        }

        var attacker = hit.attacker;
        var enemy = hit.target;

        if (!attacker)
        {
            return;
        }
        if (!enemy)
        {
            return;
        }

        var damageModifier = 0;

        foreach (var statusType in attacker.statusEffects.Where(status => status is StatusEffectType))
        {
            var attackingType = (StatusEffectType)statusType;
            foreach (var defendingType in enemy.statusEffects.Where(status => attackingType.weakTypes.Contains(status.type)))
            {
                var modifier = attackingType.weaknessModifier;
                FindObjectOfType<BattleLogSystem>()?.Log(_superEffectiveText, BattleLogType.Buff, attackingType.type, defendingType.type, modifier);
                damageModifier += modifier;
            }
            foreach (var defendingType in enemy.statusEffects.Where(status => attackingType.resistingTypes.Contains(status.type)))
            {
                var modifier = attackingType.resistanceModifier;
                FindObjectOfType<BattleLogSystem>()?.Log(_resistText, BattleLogType.Buff, attackingType.type, defendingType.type, modifier);
                damageModifier += modifier;
            }
            foreach (var defendingType in enemy.statusEffects.Where(status => attackingType.immuneTypes.Contains(status.type)))
            {
                var modifier = attackingType.immunityModifier;
                FindObjectOfType<BattleLogSystem>()?.Log(_immuneText, BattleLogType.Buff, attackingType.type, defendingType.type, modifier);
                damageModifier += modifier;
            }
        }

        hit.damage = Math.Max(0, hit.damage + damageModifier);

        switch (damageModifier)
        {
            case > 0:
                InvokeSuperEffectiveEvent(hit);
                break;
            case < 0:
                InvokeResistEvent(hit);
                break;
        }
    }

    public static int GetDamagePreview(Entity attacker, Entity target)
    {
        var damageModifier = 0;

        foreach (var statusType in attacker.statusEffects.Where(status => status is StatusEffectType))
        {
            var attackingType = (StatusEffectType)statusType;
            damageModifier += target.statusEffects
                .Where(status => attackingType.weakTypes.Contains(status.type)).Sum(_ => attackingType.weaknessModifier);
            damageModifier += target.statusEffects
                .Where(status => attackingType.resistingTypes.Contains(status.type)).Sum(_ => attackingType.resistanceModifier);
            damageModifier += target.statusEffects
                .Where(status => attackingType.immuneTypes.Contains(status.type)).Sum(_ => attackingType.immunityModifier);
        }

        return damageModifier;
    }
}