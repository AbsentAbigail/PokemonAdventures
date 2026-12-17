using System.Collections;
using System.Linq;
using PokemonMod.GameSystems;

namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectInstantPermanentTrait : StatusEffectInstant
{
    public TraitData trait;

    public override IEnumerator Process()
    {
        target.GainTrait(trait, count, true);
        yield return target.UpdateTraits();
        target.display.promptUpdateDescription = true;
        target.PromptUpdate();

        var cardData = References.PlayerData.inventory.deck.FirstOrDefault(card => card.id == target.data.id);
        if (cardData != null)
        {
            CardData.TraitStacks.Stack(
                ref cardData.traits,
                [new CardData.TraitStacks(trait, count)]
            );
        }

        SaveDeckMidBattleSystem.PromptSave();
        yield return Remove();
    }
}