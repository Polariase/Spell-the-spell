using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatBar : MonoBehaviour
{
    public Image buffer;
    public Image bar;

    public void Refresh(float fillAmount,float bufferAmount)
    {
        bar.fillAmount = fillAmount;
        buffer.fillAmount = bufferAmount;
    }

    private void Awake()
    {
        buffer = GetComponent<Image>();
        bar = transform.GetChild(0).GetComponent<Image>();
        buffer.fillAmount = 1f;
        bar.fillAmount = 1f;
    }
}
