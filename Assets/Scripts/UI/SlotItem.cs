using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotItem : MonoBehaviour
{
    public CanvasGroup group;
    public Image icon;
    public Image cooldownMask;
    public TextMeshProUGUI indexText;
    public TextMeshProUGUI useCountText;
    public bool selected = false;
    public Spell sp;

    public void InitIndex(int index)
    {
        indexText.SetText("{0}", index + 1);
    }

    public void RefreshUI(bool isSelected)
    {
        group.alpha = isSelected ? 1f : 0.3f;

        if (sp == null)
        {
            icon.enabled = false;
            useCountText.SetText("");
            cooldownMask.fillAmount = 0;
        }
        else
        {
            icon.enabled = true;
            icon.sprite = AssetManager.Instance.GetSprite(sp.arcanaId);
            icon.color = ElementManager.GetColor(sp.elementType);
            useCountText.SetText("{0}/{1}", sp.useCount, sp.maxUseCount);
        }
    }

    private void Update()
    {
        if (sp != null)
        {
            if (sp.timer.IsReady)
            {
                if (cooldownMask.fillAmount != 0f)
                {
                    cooldownMask.fillAmount = 0f;
                }
            }
            else
            {
                float progress = sp.timer.Progress;
                cooldownMask.fillAmount = 1f - progress;
            }
        }
    }

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        icon = transform.Find("ItemIcon").GetComponent<Image>();
        cooldownMask = transform.Find("CooldownMask").GetComponent<Image>();
        indexText = transform.Find("Index").GetComponent<TextMeshProUGUI>();
        useCountText = transform.Find("UseCount").GetComponent<TextMeshProUGUI>();
    }
}
