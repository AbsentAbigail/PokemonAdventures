using PokemonMod.GameSystems;

namespace PokemonMod.StatusEffectImplementations;

// Code taken from Pokefrost https://github.com/JoshArroyoPersonal/WildfrostMods/blob/master/Pokefrost/StatusEffectPickup.cs
internal class StatusEffectExtraCardReward : StatusEffectData
{
    public ExtraRewardSystem.Reward ExtraReward;

    public override void Init()
    {
        Events.OnBattleEnd += CheckBattleEnd;
        base.Init();
    }

    public void OnDestroy()
    {
        Events.OnBattleEnd -= CheckBattleEnd;
    }

    public void CheckBattleEnd()
    {
        if (!target.IsAliveAndExists())
        {
            return;
        }
        if (Battle.IsOnBoard(target) || target.data.cardType.item)
        {
            ExtraRewardSystem.Queue(((StatusEffectExtraCardReward)original).ExtraReward);
        }
    }
}