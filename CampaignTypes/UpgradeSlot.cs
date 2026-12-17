using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PokemonMod.CampaignTypes;

public class UpgradeSlot : MonoBehaviour
{
    public CardPopUpTarget pop;
    public Image image;
    public Sprite soldSprite;
    public bool running;
    public bool hover;

    public bool CanRun()
    {
        return !running && enabled;
    }

    public IEnumerator Run()
    {
        running = true;
        UnHover();
        Events.InvokeScreenShake(0.2f);
        running = false;
        yield break;
    }

    public void Hover()
    {
        if (hover || !enabled || running)
        {
            return;
        }
        hover = true;
        pop.Pop();
    }

    public void UnHover()
    {
        if (!hover)
        {
            return;
        }
        hover = false;
        pop.UnPop();
    }
}