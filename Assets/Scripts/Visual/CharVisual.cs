using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

public class CharVisual : MonoBehaviour
{
    public Color flashColor = Color.white;
    public float flashDuration = 0.2f;
    private float dissolveDuration = 1f;

    private float _currentFlashIntensity = 0f;
    private float _currentDemonLerp = 0f;
    private float _currentDissolveAmount = 0f;

    private SpriteRenderer _sr;
    private MaterialPropertyBlock _mpb;

    private Tweener _demonTween;
    private Tweener _flashTween;
    private Tweener _dissolveTween;

    private static readonly int FlashAmountID = Shader.PropertyToID("_FlashAmount");
    private static readonly int FlashColorID = Shader.PropertyToID("_FlashColor");
    private static readonly int GradientLerpID = Shader.PropertyToID("_GradientLerp");
    private static readonly int DissolveAmountID = Shader.PropertyToID("_DissolveAmount");

    private CharController owner;

    private bool _originalDummyState;
    private bool _isDissolving = false;

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _mpb = new MaterialPropertyBlock();
        UpdateShaderProperties();
        owner = GetComponentInParent<CharController>();
    }

    private void UpdateShaderProperties()
    {
        if (_sr == null) return;

        _sr.GetPropertyBlock(_mpb);

        _mpb.SetFloat(FlashAmountID, _currentFlashIntensity);
        _mpb.SetColor(FlashColorID, flashColor);
        _mpb.SetFloat(GradientLerpID, _currentDemonLerp);
        _mpb.SetFloat(DissolveAmountID, _currentDissolveAmount);
        _sr.SetPropertyBlock(_mpb);
    }

    public void SetUnboundMode(bool active)
    {
        float targetVal = active ? 1f : 0f;

        if (_demonTween != null && _demonTween.IsActive()) _demonTween.Kill();

        _demonTween = DOTween.To(() => _currentDemonLerp, x =>
        {
            _currentDemonLerp = x;
            UpdateShaderProperties();
        }, targetVal, 1f).SetEase(Ease.InSine);
    }

    public void TriggerFlash()
    {
        if (!isActiveAndEnabled) return;

        if (_flashTween != null && _flashTween.IsActive()) _flashTween.Kill();

        _currentFlashIntensity = 0f;

        _flashTween = DOTween.To(() => _currentFlashIntensity, x =>
        {
            _currentFlashIntensity = x;
            UpdateShaderProperties();
        }, 1f, flashDuration * 0.5f)
        .SetEase(Ease.InOutSine)   
        .SetLoops(2, LoopType.Yoyo)
        .OnComplete(() =>
        {
            _currentFlashIntensity = 0f;
            UpdateShaderProperties();
        });
    }

    public void TriggerDissolve(int dissolve)
    {
        if (!isActiveAndEnabled) return;

        if (_dissolveTween != null && _dissolveTween.IsActive()) _dissolveTween.Kill();
        else
        {
            _originalDummyState = owner.isDummy;
            _isDissolving = true;
        }

        float targetValue = dissolve == 1 ? 1f : 0f;

        if (dissolve == 1) _currentDissolveAmount = 0f;
        else _currentDissolveAmount = 1f;

        owner.isDummy = true;

        _dissolveTween = DOTween.To(() => _currentDissolveAmount, x =>
        {
            _currentDissolveAmount = x;
            UpdateShaderProperties();
        }, targetValue, dissolveDuration).SetEase(Ease.InOutQuad).OnComplete(() =>
        {
            owner.isDummy = _originalDummyState;
            _isDissolving = false;
        }
        );
    }

    void OnDisable()
    {
        if (_demonTween != null) _demonTween.Kill();
        if (_flashTween != null) _flashTween.Kill();
        if (_dissolveTween != null) _dissolveTween.Kill();
        if (owner != null && _isDissolving)
        {
            owner.isDummy = _originalDummyState;
            _isDissolving = false;
        }

        _currentFlashIntensity = 0f;
        _currentDemonLerp = 0f;
        _currentDissolveAmount = 0f;

        if (_sr != null) UpdateShaderProperties();
    }
}