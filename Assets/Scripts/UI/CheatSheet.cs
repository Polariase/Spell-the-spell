using DG.Tweening;
using MyPool;
using Player;
using SpellSystem;
using UnityEngine;
using UnityEngine.InputSystem;

public class CheatSheet : MonoBehaviour
{
    private RectTransform sheetRect;
    private Transform content;
    private RectTransform paperRect;
    private TextPool pool;
    private float moveTime = 0.3f;
    private bool isPlaying = false;
    private float baseHiddenY = -1080f;
    private Vector2 hiddenPos = new(0, -1080);
    private Vector2 showPos = new(0, 0);
    private bool isOpen = false;

    void Awake()
    {
        sheetRect = GetComponent<RectTransform>();
        paperRect = transform.Find("MaxHeightWindow/Paper").GetComponent<RectTransform>();
        content = transform.Find("MaxHeightWindow/Paper/Content");
        pool = PoolManager.Instance.text;
        sheetRect.anchoredPosition = hiddenPos;
    }

    public void Setup(PlayerController pc)
    {
        pc.cheatSheet = this;
        ResetEntries(pc);
    }

    public void ResetEntries(PlayerController pc)
    {
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            GameObject obj = content.GetChild(i).gameObject;
            pool.Release(obj, "Entry");
        }

        void CreateEntry(SpellSegment seg, int lv)
        {
            GameObject obj = pool.Get("Entry");
            obj.transform.SetParent(content, false);
            obj.transform.SetAsLastSibling();
            obj.transform.localScale = Vector3.one;
            Entry entryScript = obj.GetComponent<Entry>();
            if (entryScript != null)
            {
                entryScript.SetEntry(seg, lv);
            }
        }

        if (pc.knownArcana != null)
        {
            foreach (var kvp in pc.knownArcana) CreateEntry(kvp.Key, kvp.Value);
        }

        if (pc.knownElement != null)
        {
            foreach (var kvp in pc.knownElement) CreateEntry(kvp.Key, kvp.Value);
        }

        if (pc.knownModifier != null)
        {
            foreach (var kvp in pc.knownModifier) CreateEntry(kvp.Key, kvp.Value);
        }

        if (pc.knownTrail != null)
        {
            foreach (var kvp in pc.knownTrail) CreateEntry(kvp.Key, kvp.Value);
        }
    }

    public void Cheat()
    {
        ToggleSheet();
    }

    private void ToggleSheet()
    {
        if (isPlaying) return;
        isPlaying = true;
        isOpen = !isOpen;

        if (isOpen)
        {
            sheetRect.DOAnchorPos(showPos, moveTime).SetEase(Ease.OutQuart).OnComplete(() => isPlaying = false);
        }
        else
        {
            float currentScrollY = paperRect.anchoredPosition.y + 1f;
            float effectiveScroll = Mathf.Max(0, currentScrollY);
            Vector2 dynamicHiddenPos = new(0, baseHiddenY - effectiveScroll);
            sheetRect.DOAnchorPos(dynamicHiddenPos, moveTime)
                .SetEase(Ease.InQuart)
                .OnComplete(() => isPlaying = false);
        }
    }
}