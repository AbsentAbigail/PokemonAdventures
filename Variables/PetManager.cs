using System.Collections.Generic;

namespace PokemonMod.Variables;

public static class PetManager
{
    public static readonly List<string> Pets = [];

    public static void AddPets()
    {
        var pets = Pets.Clone();
        foreach (var name in Pokedex.Names)
        {
            var id = Mod.PrefixGuid(name);
            if (!pets.Contains(id))
            {
                continue;
            }

            MetaprogressionSystem.Add<string, string>("pets", id, null);
            pets.Remove(id);
        }

        foreach (var pet in pets)
        {
            MetaprogressionSystem.Add<string, string>("pets", pet, null);
        }
    }
}