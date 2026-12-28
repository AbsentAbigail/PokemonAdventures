using System;
using System.Linq;
using BattleEditor;
using Deadpan.Enums.Engine.Components.Modding;
using PokemonMod.Builders.Cards.Enemies;
using PokemonMod.Builders.Traits;
using PokemonMod.Builders.Tribes;
using PokemonMod.GameSystems;
using PokemonMod.Patches;
using PokemonMod.Variables;
using UnityEngine;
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

        public CardDataBuilder IsBaby()
        {
            CardPools.AddToPool(CardPools.BabyKey, builder._data.name);
            return builder;
        }

        public CardDataBuilder IsLegendary()
        {
            CardPools.AddToPool(CardPools.LegendaryKey, builder._data.name);
            return builder
                .WithLegendaryFrame();
        }

        public CardDataBuilder WithBossRewards(string[] rewards)
        {
            return builder._data.cardType.miniboss
                ? builder.SubscribeToAfterAllBuildEvent(card => card.SetCustomData("pokemon.rewards", new SaveCollection<string>(rewards)))
                : throw new NotSupportedException("Only Boss cards can have rewards");
        }

        public CardDataBuilder WithAncientFrame()
        {
            return builder.WithCustomFrame(CardManagerPatches.AncientKey);
        }

        public CardDataBuilder WithLegendaryFrame()
        {
            return builder.WithCustomFrame(CardManagerPatches.LegendaryKey);
        }

        private CardDataBuilder WithCustomFrame(string key)
        {
            var dictionary = CardManagerPatches.FrameLists;
            if (!dictionary.TryGetValue(key, out var framedCards))
            {
                dictionary.Add(key, [builder._data.name]);
                return builder;
            }

            dictionary[key] =
            [
                .. framedCards,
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

        public BattleDataEditor WithLickitung()
        {
            return battleEditor.GiveGobblers(pool: [Mod.GetCard(Lickitung.Name)]);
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

    extension(RectTransform source)
    {
        public Vector2 GetSize()
        {
            return source.rect.size;
        }

        public float GetWidth()
        {
            return source.rect.size.x;
        }

        public float GetHeight()
        {
            return source.rect.size.y;
        }

        /// <summary>
        /// Sets the sources RT size to the same as the toCopy's RT size.
        /// </summary>
        public void SetSize(RectTransform toCopy)
        {
            source.SetSize(toCopy.GetSize());
        }

        /// <summary>
        /// Sets the sources RT size to the same as the newSize.
        /// </summary>
        public void SetSize(Vector2 newSize)
        {
            source.SetSize(newSize.x, newSize.y);
        }

        /// <summary>
        /// Sets the sources RT size to the new width and height.
        /// </summary>
        public void SetSize(float width, float height)
        {
            source.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            source.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        }

        public void SetWidth(float width)
        {
            source.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        }

        public void SetHeight(float height)
        {
            source.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        }
    }
}