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

    private readonly Vector3 _hoverScale = new(0.003f, 0.003f, 0f);
    private Vector3? _originalScale;
    
    public void Hover()
    {
        if (hover || !enabled || running)
        {
            return;
        }
        hover = true;
        _originalScale ??= image.transform.localScale;
        LeanTween.scale(image.gameObject, _originalScale.Value + _hoverScale, 0.05f);
        pop.Pop();
    }

    public void UnHover()
    {
        if (!hover)
        {
            return;
        }
        hover = false;
        LeanTween.scale(image.gameObject, _originalScale!.Value, 0.05f);
        pop.UnPop();
    }
}