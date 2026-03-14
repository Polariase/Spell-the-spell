using Player;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    public StatBar hpBar;
    public StatBar mpBar;
    public StatBar spBar;
    public TextMeshProUGUI hpValue;
    public TextMeshProUGUI mpValue;
    public TextMeshProUGUI spValue;
    public int currentHPValue;
    public int currentMPValue;
    public int currentSPValue;
    public PlayerController pc;

    public CheatSheet cheatSheet;
    public QuickSlot quickSlot;
    public static HUDManager Instance { get; private set; }

    public void UpdateHPUI(float current,float fillAmount,float bufferAmount)
    {
        hpBar.Refresh(fillAmount, bufferAmount);
        if (currentHPValue != (int)current)
        {
            currentHPValue = (int)current;
            hpValue.SetText("{0}", currentHPValue);
        }
    }

    public void UpdateMPUI(float current, float fillAmount, float bufferAmount)
    {
        mpBar.Refresh(fillAmount, bufferAmount);
        if (currentMPValue != (int)current)
        {
            currentMPValue = (int)current;
            mpValue.SetText("{0}", currentMPValue);
        }
    }

    public void UpdateSPUI(float current, float fillAmount, float bufferAmount)
    {
        spBar.Refresh(fillAmount, bufferAmount);
        if (currentSPValue != (int)current)
        {
            currentSPValue = (int)current;
            spValue.SetText("{0}", currentSPValue);
        }
    }

    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        Transform stats = transform.Find("Bottom/Stats");
        hpBar = stats.Find("HP/HPBuffer").GetComponent<StatBar>();
        mpBar = stats.Find("MP/MPBuffer").GetComponent<StatBar>();
        spBar = stats.Find("SP/SPBuffer").GetComponent<StatBar>();
        hpValue = stats.Find("HP/HPValue").GetComponent<TextMeshProUGUI>();
        mpValue = stats.Find("MP/MPValue").GetComponent<TextMeshProUGUI>();
        spValue = stats.Find("SP/SPValue").GetComponent<TextMeshProUGUI>();
        cheatSheet = GetComponentInChildren<CheatSheet>();
        quickSlot = GetComponentInChildren<QuickSlot>();
        gameObject.SetActive(false);
    }

    public void Setup(PlayerController ctrl)
    {
        pc = ctrl;

        UnsubscribeEvents();
        SubscribeEvents();

        // 2. 立即刷新一次数值
        ctrl.hp.Notify();
        ctrl.mp.Notify();
        ctrl.sp.Notify();

        // 3. 将 Player 传递给子模块
        cheatSheet.Setup(ctrl);
        quickSlot.Setup(ctrl);

        // 4. 显示 UI
        gameObject.SetActive(true);
    }

    public void Cleanup()
    {
        UnsubscribeEvents();
        pc = null;
        gameObject.SetActive(false);

        quickSlot.Cleanup();
    }

    private void SubscribeEvents()
    {
        if (pc == null) return;
        pc.hp.OnChanged += UpdateHPUI;
        pc.mp.OnChanged += UpdateMPUI;
        pc.sp.OnChanged += UpdateSPUI;
    }

    private void UnsubscribeEvents()
    {
        if (pc == null) return;
        pc.hp.OnChanged -= UpdateHPUI;
        pc.mp.OnChanged -= UpdateMPUI;
        pc.sp.OnChanged -= UpdateSPUI;
    }
}
