using BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Popup : MonoBehaviour
{
    public TextMeshPro tmp;
    private Sequence mySequence;

    public void Init(PopupData data, int num, Vector3 pos)
    {
        tmp.SetText(data.format, num);
        tmp.color = data.color;
        tmp.fontStyle = data.fontStyle;
        tmp.fontSize = data.fontSize;
        gameObject.transform.position = pos;
        transform.localScale = Vector3.one;
        tmp.alpha = 1f;
        transform.rotation = Quaternion.identity;
        DoPopup(data.type);
    }

    public void Init(PopupData data, Vector3 pos)
    {
        tmp.SetText(data.format);
        tmp.color = data.color;
        tmp.fontStyle = data.fontStyle;
        tmp.fontSize = data.fontSize;
        gameObject.transform.position = pos;
        transform.localScale = Vector3.one;
        tmp.alpha = 1f;
        transform.rotation = Quaternion.identity;
        DoPopup(data.type);
    }

    private void DoPopup(PopupType type)
    {
        if (mySequence != null && mySequence.IsActive()) mySequence.Kill();
        mySequence = DOTween.Sequence();

        switch (type)
        {
            case PopupType.EffectiveDamage:
                AnimCritical();
                break;
            case PopupType.Damage:
                AnimNormal();
                break;
            case PopupType.WeakDamage:
                AnimWeak();
                break;
            case PopupType.PerfectChant:
            case PopupType.NormalChant:
                AnimChant();
                break;
            case PopupType.BadChant:
            case PopupType.AwfulChant:
                AnimFail();
                break;
            case PopupType.Crash:
                AnimCrash();
                break;
            case PopupType.DemonUnbound:
                AnimDemonUnbound();
                break;
            case PopupType.ExpGain:
                AnimExp();
                break;
            default:
                AnimNormal();
                break;
        }

        mySequence.OnComplete(() => PopupManager.Instance.Release(gameObject));
    }

    private void AnimCritical()
    {
        transform.localScale = Vector3.one * 1.3f;

        mySequence.Append(transform.DOPunchScale(Vector3.one * 1f, 0.7f, 10, 1f));

        Vector3 endPos = transform.position + Vector3.up * 2.5f + (Vector3)Random.insideUnitCircle * 0.5f;
        mySequence.Join(transform.DOMove(endPos, 1.0f).SetEase(Ease.OutExpo));

        mySequence.Insert(0.7f, tmp.DOFade(0f, 0.3f));
    }

    private void AnimNormal()
    {
        transform.localScale = Vector3.zero;

        mySequence.Append(transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack));

        Vector3 endPos = transform.position + Vector3.up * 1.5f + Vector3.right * Random.Range(-0.5f, 0.5f);
        mySequence.Join(transform.DOMove(endPos, 0.8f).SetEase(Ease.OutCirc));

        mySequence.Insert(0.5f, tmp.DOFade(0f, 0.3f));
    }

    private void AnimWeak()
    {
        Vector3 endPos = transform.position + new Vector3(0.5f, 0.5f, 0);
        mySequence.Append(transform.DOMove(endPos, 0.8f).SetEase(Ease.Linear));
        mySequence.Join(tmp.DOFade(0.5f, 0.8f));
    }


    private void AnimChant()
    {
        transform.localScale = Vector3.zero;
        transform.rotation = Quaternion.identity;
        tmp.alpha = 0f;
        mySequence.Append(transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack));
        mySequence.Join(tmp.DOFade(1f, 0.2f));
        mySequence.Join(transform.DOPunchRotation(new Vector3(0, 0, 30f), 0.5f, 10, 1f));
        Vector3 endPos = transform.position + Vector3.up * 2.5f;
        endPos.x += Random.Range(-0.3f, 0.3f);

        mySequence.Join(transform.DOMove(endPos, 1.2f).SetEase(Ease.OutQuad));
        mySequence.Insert(0.8f, tmp.DOFade(0f, 0.4f));
        mySequence.Insert(0.8f, transform.DOScale(Vector3.one * 1.1f, 0.4f));
    }


    private void AnimFail()
    {
        transform.localScale = Vector3.one;

        mySequence.Append(transform.DOPunchPosition(Vector3.right * 0.5f, 0.5f, 12, 1f));

        mySequence.Append(transform.DOMove(transform.position + Vector3.down * 0.5f, 0.3f));
        mySequence.Join(tmp.DOFade(0f, 0.3f));
    }

    private void AnimCrash()
    {
        transform.localScale = Vector3.one;
        tmp.alpha = 1f;
        mySequence.Append(transform.DOPunchPosition(Vector3.one * 0.5f, 0.3f, 30, 90, false));
        mySequence.Join(transform.DOPunchScale(Vector3.one * 0.5f, 0.2f, 10, 1f));
        mySequence.Insert(0.2f, transform.DOMove(transform.position + Vector3.down * 1.5f, 0.4f).SetEase(Ease.InBack));
        mySequence.Insert(0.2f, tmp.DOFade(0f, 0.4f));
    }

    private void AnimDemonUnbound()
    {
        transform.localScale = Vector3.zero;
        transform.rotation = Quaternion.Euler(0, 0, Random.value > 0.5f ? 180f : -180f);
        tmp.alpha = 1f;
        mySequence.Append(transform.DOScale(Vector3.one * 1.3f, 0.6f).SetEase(Ease.InCubic));
        mySequence.Join(transform.DORotate(Vector3.zero, 0.6f).SetEase(Ease.InCubic));

        mySequence.Append(transform.DOPunchScale(Vector3.one * 0.3f, 0.5f, 20, 1f));

        Vector3 endPos = transform.position + Vector3.up * 1f;

        mySequence.Append(transform.DOMove(endPos, 0.4f).SetEase(Ease.Linear));
        mySequence.Join(transform.DOScale(Vector3.one * 3f, 0.4f).SetEase(Ease.InExpo));
        mySequence.Join(tmp.DOFade(0f, 0.4f));
    }

    private void AnimExp()
    {
        transform.localScale = Vector3.zero;
        tmp.alpha = 0f;
        transform.rotation = Quaternion.Euler(0, 0, Random.Range(-15f, 15f));

        mySequence.Append(transform.DOScale(Vector3.one * 1.2f, 0.3f).SetEase(Ease.OutBack));
        mySequence.Join(tmp.DOFade(1f, 0.2f));

        mySequence.Join(transform.DORotate(Vector3.zero, 0.4f).SetEase(Ease.OutBack));

        Vector3 startPos = transform.position;
        Vector3 peakPos = startPos + Vector3.up * 1.5f + Vector3.right * Random.Range(-0.5f, 0.5f);

        mySequence.Join(transform.DOMove(peakPos, 0.6f).SetEase(Ease.OutCirc));

        mySequence.AppendInterval(0.7f);

        mySequence.Append(transform.DOMove(peakPos + Vector3.up * 0.5f, 0.8f).SetEase(Ease.Linear));
        mySequence.Join(tmp.DOFade(0f, 0.6f).SetEase(Ease.InQuad));
        mySequence.Join(transform.DOScale(Vector3.zero, 0.6f));
    }

    private void Awake()
    {
        tmp = GetComponent<TextMeshPro>();
    }

    private void OnDisable()
    {
        transform.DOKill();
    }
}
