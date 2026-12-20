using System;
using System.Linq;
using BattleEditor;
using Deadpan.Enums.Engine.Components.Modding;
using PokemonMod.Builders.Traits;
using PokemonMod.Builders.Tribes;
using PokemonMod.GameSystems;
using PokemonMod.Patches;
using PokemonMod.Variables;
using Object = UnityEngine.Object;

namespace PokemonMod.Helpers;

public static class Extensions
{
    extension(CardDataBuilder builder)
    {
        public CardDataBuilder DropsBling(int amount)
        {
            return builder.WithValue(amount * 36);
        }

        public CardDataBuilder EvolvesInto(string evolvesInto)
        {
            Evolutions.EvolutionPairs.Add((builder._data.name, evolvesInto));
            return builder;
        }

        public CardDataBuilder MakePet()
        {
            PetManager.Pets.Add(builder._data.name);
            return builder;
        }

        public CardDataBuilder ReplacePreRun(params string[] replacements)
        {
            return builder.SubscribeToAfterAllBuildEvent(card =>
            {
                var replaceWith = new SaveCollection<string>(replacements);
                card.SetCustomData("pokemon.replacePreRun", replaceWith);
            });
        }

        public CardDataBuilder InUnitPool()
        {
            PokemonTribe.AddToUnitPool(builder._data.name);
            return builder;
        }

        public CardDataBuilder InItemPool()
        {
            PokemonTribe.AddToItemPool(builder._data.name);
            return builder.WithPools("GeneralUnitPool");
        }

        public CardDataBuilder IsBerry()
        {
            CardPools.AddToPool(CardPools.BerryKey, builder._data.name);
            return builder
                .SubscribeToAfterAllBuildEvent(card =>
                {
                    card.traits =
                    [
                        .. card.traits,
                        Mod.TStack("Consume"),
                        Mod.TStack(Berry.Name),
                    ];
                });
        }

        public CardDataBuilder IsPokeMartItem()
        {
            CardPools.AddToPool(CardPools.PokeMartItemKey, builder._data.name);
            return builder;
        }

        public CardDataBuilder IsPokeMartUnit()
        {
            CardPools.AddToPool(CardPools.PokeMartUnitKey, builder._data.name);
            return builder;
        }

        public CardDataBuilder WithBossRewards(string[] rewards)
        {
            return builder._data.cardType.miniboss
                ? builder.SubscribeToAfterAllBuildEvent(card => card.SetCustomData("pokemon.rewards", new SaveCollection<string>(rewards)))
                : throw new NotSupportedException("Only Boss cards can have rewards");
        }

        public CardDataBuilder WithAncientFrame()
        {
            CardManagerPatches.AncientCards =
            [
                .. CardManagerPatches.AncientCards,
                builder._data.name,
            ];
            return builder;
        }
    }

    extension(BattleDataEditor battleEditor)
    {
        public BattleDataEditor WithAce(string cardName, string upgradeName)
        {
            CharmedAceSystem.Profiles =
            [
                .. CharmedAceSystem.Profiles,
                new CharmedAceSystem.Profile
                {
                    CardDataName = Mod.GetCard(cardName), Upgrade = Mod.GetCardUpgrade(upgradeName),
                },
            ];

            return battleEditor;
        }
    }

    public static object GetCustomDataOrNull(this CardData cardData, string key)
    {
        return cardData.customData?.Get<object>(key, null);
    }

    public static CardUpgradeDataBuilder InCharmPool(this CardUpgradeDataBuilder builder)
    {
        PokemonTribe.AddToCharmPool(builder._data.name);
        return builder;
    }

    public static StatusEffectDataBuilder IsReaction(this StatusEffectDataBuilder statusEffectDataBuilder)
    {
        return statusEffectDataBuilder
            .WithIsReaction(true)
            .FreeModify(status => status.descColorHex = "F99C61");
    }

    public static void PlayApplyAnimation(this StatusEffectData status)
    {
        if (Object.FindObjectOfType<VfxStatusSystem>() is not { } hitSystem)
        {
            return;
        }
        if (!hitSystem.profileLookup.TryGetValue(status.type, out var profile) || profile == null || !profile.applyEffectPrefab)
        {
            return;
        }

        var transform = status.target.transform;
        hitSystem.CreateEffect(profile.applyEffectPrefab, transform.position, transform.lossyScale);
    }

    public static bool AllApply(this TargetConstraint[] constraints, Entity entity)
    {
        return constraints.All(constraint => constraint.Check(entity));
    }
}