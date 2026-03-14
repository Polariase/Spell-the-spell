using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Fade : MonoBehaviour
{
    public SpriteRenderer sprite;
    public float fadeTime = 0.5f;
    public Coroutine running;
    public static AnimationCurve easeIn = new(
        new Keyframe(0f, 0f, 0f, 0f),
        new Keyframe(1f, 1f, 1.5f, 0f)
    );

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    public void TriggerFade()
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(FadeCoroutine());
    }

    public void Recover()
    {
        if (running != null) StopCoroutine(running);
        Color orig = sprite.color;
        sprite.color = new Color(orig.r, orig.g, orig.b, 1f);
    }

    IEnumerator FadeCoroutine()
    {

        Color orig = sprite.color;
        float t = 0f;
        while (t < fadeTime)
        {
            float n = easeIn.Evaluate(t / fadeTime);
            float a = Mathf.Lerp(orig.a, 0f, n);
            sprite.color = new Color(orig.r, orig.g, orig.b, a);
            t += Time.deltaTime;
            yield return null;
        }
        sprite.color = new Color(orig.r, orig.g, orig.b, 0f);
        running = null;
    }
}
