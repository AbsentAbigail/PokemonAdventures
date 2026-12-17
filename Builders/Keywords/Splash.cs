using Deadpan.Enums.Engine.Components.Modding;
using HarmonyLib;
using JetBrains.Annotations;
using PokemonMod.Builders.Interfaces;

namespace PokemonMod.Builders.Keywords;

[UsedImplicitly]
public class Splash : IKeywordBuilder
{
    public DataFileBuilder<KeywordData, KeywordDataBuilder> Builder()
    {
        return new KeywordDataBuilder(Mod.Instance)
            .Create(Name)
            .WithTitle("Splash")
            .WithTitleColour(KeywordColours.Blue)
            .WithShowName(true)
            .WithDescription(
                "When evolving, gain permanent <keyword=attack>|Splish splash")
            .WithBodyColour(KeywordColours.White)
            .WithNoteColour(KeywordColours.Blue)
            .WithCanStack(true);
    }

    public static string Name { get; } = AccessTools.GetOutsideCaller().DeclaringType!.Name.ToLower();
}