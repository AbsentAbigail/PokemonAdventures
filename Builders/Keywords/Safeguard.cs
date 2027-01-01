using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;

namespace PokemonMod.Builders.Keywords;

[UsedImplicitly]
public class Safeguard : IKeywordBuilder
{
    public DataFileBuilder<KeywordData, KeywordDataBuilder> Builder()
    {
        return new KeywordDataBuilder(Mod.Instance)
            .Create(Name)
            .WithTitle("Safeguard")
            .WithTitleColour(KeywordColours.Safeguard)
            .WithDescription("""
                             When debuffed, <keyword=cleanse>
                             |Counts down when activated
                             """)
            .WithBodyColour(KeywordColours.White)
            .WithNoteColour(KeywordColours.Safeguard)
            .WithCanStack(true);
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name.ToLower();
}