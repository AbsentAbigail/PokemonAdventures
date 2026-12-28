using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PokemonMod.CardFrames;

// If your custom card frame needs differ drastically, consider extending this class for each frame.
// Call AddCustomFrame<T> instead of AddCustomFrame
public class CustomCardFrameSetter : MonoBehaviour
{
    public CardFrameSetter cardFrameSetter;
    public Dictionary<string, Sprite> sprites;
    public string pool;

    public virtual void Init(Dictionary<string, Sprite> dictionary, string pool)
    {
        cardFrameSetter = gameObject.GetComponentInChildren<CardFrameSetter>();
        sprites = dictionary;
        this.pool = pool;
    }

    //Rather than outright replacing the CardFrameSetter, it's easier just to "extend" it
    public virtual void Load(int num)
    {
        if (cardFrameSetter.loaded) { return; }

        cardFrameSetter.Load(num);

        //There might be a spriterenderer or ImageSprite you want to use (unlikely). Then this for loop needs to be changed.
        foreach (var image in GetComponentsInChildren<Image>(true))
        {
            if (!sprites.ContainsKey(image.name))
            {
                continue;
            }

            image.sprite = GetSprite(image.name, num);
            if (image.name == "FrameOutline")
            {
                image.color = Color.white;
            }
        }
    }

    public virtual Sprite GetSprite(string name, int num)
    {
        return sprites.ContainsKey(name + num) ? sprites[name + num] : sprites[name];
    }

    //If you extend this class, these methods might be useful
    public virtual void CreateCallback()
    {
    } //Occurs when the card is first created; might be useless.

    public virtual void GetCallback()
    {
    } //Occurs when the card is being reused by another card

    public virtual void PoolCallback()
    {
    } //Occurs when the card is no longer needs to be on-screen

    public virtual void DestroyCallback()
    {
    } //Occurs when the card is destroyed (OnDestroy also works)
}