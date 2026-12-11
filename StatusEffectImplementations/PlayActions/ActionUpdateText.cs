using System.Collections;

namespace PokemonMod.StatusEffectImplementations.PlayActions;

internal class ActionUpdateText(Entity entity) : PlayAction
{
    public override IEnumerator Run()
    {
        entity.display.promptUpdateDescription = true;
        entity.PromptUpdate();
        yield break;
    }
}