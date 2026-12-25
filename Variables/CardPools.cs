using System.Collections.Generic;

namespace PokemonMod.Variables;

public static class CardPools
{
    private static readonly Dictionary<string, List<string>> Pools = [];
    private static readonly Dictionary<string, List<string>> OriginalPools = [];

    public const string PokeMartItemKey = "PokeMartItems";
    public const string PokeMartUnitKey = "PokeMartUnits";
    public const string BerryKey = "Berries";
    public const string LegendaryKey = "Legendaries";
    public const string BabyKey = "Babies";

    public static void AddToPool(string poolName, string cardName)
    {
        if (OriginalPools.TryGetValue(poolName, out var pool))
        {
            pool.Add(cardName);
            return;
        }
        OriginalPools.Add(poolName, [cardName]);
    }

    public static string PullFromPool(string poolName)
    {
        if (!Pools.TryGetValue(poolName, out var pool))
        {
            Pools.Add(poolName, []);
            pool = Pools[poolName];
        }
        if (pool is not { Count: > 0 })
        {
            pool.AddRange(OriginalPools[poolName]);
        }
        var item = pool.RandomItem();
        pool.Remove(item);
        return item;
    }

    public static string[] PullFromPool(string poolName, int count)
    {
        List<string> result = [];
        for (var i = 0; i < count; i++)
        {
            result.Add(PullFromPool(poolName));
        }
        return result.ToArray();
    }

    public static string[] GetFullPool(string poolName)
    {
        OriginalPools.TryGetValue(poolName, out var pool);
        return pool?.ToArray() ?? [];
    }

    public static void ClearPools()
    {
        Pools.Clear();
    }
}