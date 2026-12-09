using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Helpers;

namespace PokemonMod.Patches;

[HarmonyPatch(typeof(CardUpgradeData), nameof(CardUpgradeData.Assign), typeof(CardData))]
public class CardUpgradeDataPatches
{
    public static readonly string ChangeHpKey = Mod.PrefixGuid("upgradeHPChanges");
    public static readonly string ChangeDamageKey = Mod.PrefixGuid("upgradeDamageChanges");
    public static readonly string ChangeCounterKey = Mod.PrefixGuid("upgradeCounterChanges");
    
    [UsedImplicitly]
    private static void Postfix(CardUpgradeData __instance, CardData cardData)
    {
        UpdateStatNote(cardData, ChangeHpKey, __instance.hpChange);
        UpdateStatNote(cardData, ChangeDamageKey, __instance.damageChange);
        UpdateStatNote(cardData, ChangeCounterKey, __instance.counterChange);
    }

    private static void UpdateStatNote(CardData cardData, string stat, int difference)
    {
        if (difference == 0)
        {
            return;
        }
        
        if (cardData.GetCustomDataOrNull(stat) is int value)
        {
            cardData.SetCustomData(stat, value + difference);
            return;
        }
        
        cardData.SetCustomData(stat, difference);
    }
}