using System.Collections;

namespace PokemonMod.StatusEffectImplementations;

public class StatusEffectInstantSummonRandomFromPool : StatusEffectInstantSummon
{
    public CardData[] pool;

    public override IEnumerator Process()
    {
        Routine.Clump clump = new();
        var amount = GetAmount();
        for (var i = 0; i < amount; i++)
        {
            var card = pool.RandomItem().Clone();
            targetSummon.summonCard = card;
            clump.Add(TrySummon());
            yield return clump.WaitForEnd();
        }

        yield return Remove();
    }
}