using DG.Tweening;
using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class MagicCircleController : MonoBehaviour
{
    public GameObject magicCircle;
    public CharController character;
    public SpriteRenderer sr;
    public float decelerationTime = 0.5f;
    public float rotationSpeed = 45f;
    public float maxScale = 1.5f;
    public float minScale = 0.3f;
    public bool running = false;

    private void Awake()
    {
        magicCircle = transform.GetChild(0).gameObject;
        sr = magicCircle.GetComponent<SpriteRenderer>();
        character = magicCircle.GetComponentInParent<CharController>();
        magicCircle.transform.localScale = Vector3.one * minScale;
    }

    public void SetActive(bool state)
    {
        magicCircle.transform.DOKill();
        running = state;
        if(state)
        {
            ActivateMagicCircle();
        }
        else
        {
            DeactivateMagicCircle();
        }
    }

    private void ActivateMagicCircle()
    {
        magicCircle.SetActive(true);
        if (character != null) sr.color = ElementManager.GetColor(character.majorType);
        magicCircle.transform.localScale = Vector3.one * minScale;
        magicCircle.transform.DOScale(maxScale, decelerationTime).SetEase(Ease.OutQuart);
    }

    private void DeactivateMagicCircle()
    {
        magicCircle.transform.DOScale(minScale, 0.3f).SetEase(Ease.InCubic).OnComplete(() =>
        {
            magicCircle.SetActive(false);
        });
    }

    public void RunMagicCircle()
    {
        if (!running)
            return;
        if (magicCircle.activeSelf)
        {
            magicCircle.transform.Rotate(rotationSpeed * Time.deltaTime * Vector3.forward);
        }
    }

    void Update()
    {
        RunMagicCircle();
    }
}
