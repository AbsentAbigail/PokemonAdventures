using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;
using PokemonMod.CampaignTypes;
using PokemonMod.Helpers;
using UnityEngine.Localization.Components;

namespace PokemonMod.Builders.CampaignNodeTypes;

[UsedImplicitly]
public class PokeMart : ICampaignNodeTypeBuilder
{
    public DataFileBuilder<CampaignNodeType, CampaignNodeTypeBuilder> Builder()
    {
        return new CampaignNodeTypeBuilder(Mod.Instance)
            .Create<CampaignNodeTypePokeMart>(Name)
            .WithZoneName("PokeMart")
            .WithCanEnter(true)
            .WithInteractable(true)
            .WithCanSkip(true) // If you want this node unskippable, replace this line with .WithMustClear(true)
            .WithCanLink(true)
            .WithLetter("€")
            .SubscribeToAfterAllBuildEvent(data =>
            {
                var mapNode = Mod.TryGet<CampaignNodeType>("CampaignNodeGold").mapNodePrefab.InstantiateKeepName();
                mapNode.name = Mod.PrefixGuid(Name);
                data.mapNodePrefab = mapNode;

                mapNode.label.GetComponentInChildren<LocalizeStringEvent>().StringReference = Mod.GetLocalizedString("PokeMartRibbon");

                mapNode.spriteOptions = [Mod.GetMapSprite("PokeMart", pivotHeight: 0.1f)];
                mapNode.clearedSpriteOptions = [Mod.GetMapSprite("PokeMart", pivotHeight: 0.1f)];

                var nodeObject = mapNode.gameObject;
                nodeObject.transform.SetParent(PrefabHolder.Get().transform);
            });
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name;
}