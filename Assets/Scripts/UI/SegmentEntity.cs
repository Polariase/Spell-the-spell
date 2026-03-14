using UnityEngine;
using DG.Tweening;
using SpellSystem;
using UnityEngine.InputSystem;
using Unity.VisualScripting;
using TMPro;
using Player;
using EasyTextEffects;
using System.Text;
using UnityEngine.UI;

public class SegmentEntity : MonoBehaviour
{
    public Collider2D trigger;
    public CanvasGroup fKey;
    private GameObject _infoTextObj;
    private float MaxRadius
    {
        get
        {
            if (PlayerController.Instance == null) return 0f;
            return PlayerController.Instance.GetLevel(_segment) switch
            {
                < 0 => 0f,
                int lv => 4f + lv * 1.2f
            };
        }
    }

    private float duration = 1f;  
    private static readonly int CenterID = Shader.PropertyToID("_WaveCenter");
    private static readonly int RadiusID = Shader.PropertyToID("_WaveRadius");
    private CanvasGroup newText;
    private Transform segText;
    private float _currentRadius = 0f;
    private Tween _waveTween;
    private SpellSegment _segment;

    private void Awake()
    {
        trigger = GetComponent<Collider2D>();
        fKey = transform.Find("EntityCanvas/F").GetComponent<CanvasGroup>();
        newText = transform.Find("EntityCanvas/New").GetComponent<CanvasGroup>();
        segText = transform.Find("EntityCanvas/Text").transform;
        _segment = MagicTrident.Instance;
        fKey.alpha = 0f;
    }

    private void Start()
    {
        CheckNewStatus();
    }

    public void Initialize(SpellSegment data)
    {
        _segment = data;
        SpawnInfoText();
        CheckNewStatus(); 
    }

    private void SpawnInfoText()
    {
        ReleaseInfoText();

        if (segText == null || _segment == null) return;

        string key = _segment.SegmentTypeString();
        _infoTextObj = PoolManager.Instance.text.Get(key);
        var tmp = _infoTextObj.GetComponent<TextMeshProUGUI>();
        if (tmp != null) tmp.SetText(_segment.segmentName);
        _infoTextObj.transform.SetParent(segText, false);
        _infoTextObj.transform.localScale = Vector3.one;
        _infoTextObj.layer = LayerMask.NameToLayer("Dream");
        LayoutRebuilder.ForceRebuildLayoutImmediate(segText.GetComponent<RectTransform>());
        _infoTextObj.GetComponent<TextEffect>().Refresh();
    }

    public void ReleaseInfoText()
    {
        if (_infoTextObj != null && PoolManager.Instance != null)
        {
            PoolManager.Instance.text.Release(_infoTextObj, _infoTextObj.GetComponent<PoolItem>().key);
            _infoTextObj = null;
        }
    }

    public void OnInteract()
    {
        if (_segment != null)
        {
            DreamUIManager.Instance.ToggleDetail(_segment);
        }
    }

    public void CheckNewStatus()
    {
        if (_segment == null || newText == null) return;
        int level = PlayerController.Instance.GetLevel(_segment);
        float isNew = level < 0 ? 1f : 0f;
        if (newText.alpha != isNew)
        {
            newText.alpha = isNew;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var dreamPlayer = other.GetComponent<DreamPlayerController>();
        if (dreamPlayer != null)
        {
            ExpandWave();
            fKey.alpha = 1f;
            dreamPlayer.currentInteraction = this;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        var dreamPlayer = other.GetComponent<DreamPlayerController>();
        if (dreamPlayer != null)
        {
            RetractWave();
            fKey.alpha = 0f;
            if (dreamPlayer.currentInteraction == this)
            {
                DreamUIManager.Instance.TryCloseDetail();
                dreamPlayer.currentInteraction = null;
            }
        }
    }

    public void ExpandWave()
    {
        float radius = MaxRadius;
        if (radius <= 0.01f) return;

        _waveTween?.Kill();
        Shader.SetGlobalVector(CenterID, transform.position);

        float ratio = 1f - (_currentRadius / radius);
        float finalDuration = duration * ratio;
        _waveTween = DOTween.To(() => _currentRadius, x => _currentRadius = x, radius, finalDuration)
            .SetEase(Ease.OutCubic)
            .OnUpdate(UpdateShaderRadius);
    }

    public void RetractWave()
    {
        float radius = MaxRadius;
        if (radius <= 0.01f) return;

        if (DOTween.instance == null)
            return;
        _waveTween?.Kill();

        float ratio = _currentRadius / radius;
        float retractDuration = (duration / 2f) * ratio;
        _waveTween = DOTween.To(() => _currentRadius, x => _currentRadius = x, 0f, retractDuration)
            .SetEase(Ease.InCubic)
            .OnUpdate(UpdateShaderRadius)
            .OnComplete(() => {
                _currentRadius = 0f;
                UpdateShaderRadius();
            });
    }


    private void UpdateShaderRadius()
    {
        Shader.SetGlobalFloat(RadiusID, _currentRadius);
    }

    private void OnDestroy()
    {
        ReleaseInfoText();
        if (DOTween.instance != null)
            _waveTween?.Kill();
    }
}