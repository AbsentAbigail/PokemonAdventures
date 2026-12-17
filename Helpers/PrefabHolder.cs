using UnityEngine;

namespace PokemonMod.Helpers;

public static class PrefabHolder
{
    private static GameObject _holder;

    public static void Init()
    {
        _holder = new GameObject(Mod.PrefixGuid("prefab_holder"));
        Object.DontDestroyOnLoad(_holder);
        _holder.SetActive(false);
    }

    public static void Destroy()
    {
        _holder.Destroy();
    }

    public static GameObject Get()
    {
        return _holder;
    }
}