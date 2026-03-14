using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SpellSystem;
using MyPool;
using UnityEngine.UI;
using EasyTextEffects;
using TMPro;
using Unity.VisualScripting;

public class NPCChantController : MonoBehaviour
{
    private NPCController _npc;
    public GameObject canvas;
    public GameObject spellBox;
    public TextPool textPool;
    public MagicCircleController circle;
    public float baseTypingSpeed = 4f;
    public bool IsDamaged;

    private List<GameObject> activeTexts = new();
    private List<SpellSegment> currentSegments = new();
    private Coroutine chantCoroutine;
    public bool IsChanting { get; private set; }

    private void Awake()
    {
        _npc = GetComponent<NPCController>();
        canvas = transform.Find("NPCCanvas").gameObject;
        spellBox = canvas.transform.Find("SpellBoxView/SpellBox").gameObject;
        textPool = PoolManager.Instance.text;
        circle = GetComponent<MagicCircleController>();
    }

    public void OnTakeDamage()
    {
        IsDamaged = true;
    }

    public void StartChant(string spellFormula)
    {
        if (IsChanting || _npc.anim.Dead || _npc.anim.Jump) return;
        string[] words = spellFormula.Split(' ');
        List<SpellSegment> planSegments = new();

        foreach (var word in words)
        {
            SpellSegment seg = SpellParser.ParseSegment(word);
            if (seg != null) planSegments.Add(seg);
        }

        if (planSegments.Count == 0) return;

        IsChanting = true;
        _npc.anim.SetChant(true);
        canvas.SetActive(true);
        circle.SetActive(true);
        _npc.nature?.OnChantStateChanged(_npc, true);

        chantCoroutine = StartCoroutine(ChantRoutine(planSegments));
    }


    public void Interrupt()
    {
        if (!IsChanting) return;

        if (chantCoroutine != null) StopCoroutine(chantCoroutine);

        ClearSpell();
        IsChanting = false;
        _npc.anim.SetChant(false);
        canvas.SetActive(false);
        circle.SetActive(false);
        _npc.nature?.OnChantStateChanged(_npc, false);
    }

    private IEnumerator ChantRoutine(List<SpellSegment> plan)
    {
        IsDamaged = false;
        float speedMultiplier = _npc.nature?.chantSpeedScale ?? 1f;
        float actualTypingSpeed = baseTypingSpeed * speedMultiplier * _npc.difficulty;
        yield return new WaitForSeconds(0.2f);

        foreach (var segment in plan)
        {
            if (!_npc.CostMP(segment))
            {
                Debug.Log($"{_npc.name} run out of mana during chant!");
                if (currentSegments.Count > 0)
                {
                    yield return new WaitForSeconds(0.2f);
                    EndChant();
                    yield break;
                }
                else
                    Interrupt();
                yield break;
            }
            int charCount = segment.id.Length;
            float requiredTime = charCount / actualTypingSpeed;
            yield return new WaitForSeconds(requiredTime);

            currentSegments.Add(segment);

            AppendText(segment.SegmentTypeString(), segment.segmentName);

            if (IsDamaged)
            {
                yield return new WaitForSeconds(0.2f);
                EndChant();
                yield break;
            }
        }

        yield return new WaitForSeconds(0.2f);
        EndChant();
    }

    public void EndChant()
    {
        if (!IsChanting) return;
        if (!_npc.anim.Dead)
        {
            Spell product = SpellParser.Compose(_npc, currentSegments);
            _npc.AutoEquipSpell(product);
        }
        Interrupt();
    }

    private void AppendText(string key, string content)
    {
        GameObject text = textPool.Get(key);
        text.GetComponent<TextMeshProUGUI>().SetText(content);
        activeTexts.Add(text);
        text.transform.SetParent(spellBox.transform, false);
        text.transform.SetAsLastSibling();
        text.transform.localScale = Vector3.one;
        LayoutRebuilder.ForceRebuildLayoutImmediate(spellBox.GetComponent<RectTransform>());
        text.GetComponent<TextEffect>().Refresh();
    }

    private void ClearSpell()
    {
        currentSegments.Clear();
        foreach (GameObject text in activeTexts)
        {
            textPool.Release(text, text.GetComponent<PoolItem>().key);
        }
        activeTexts.Clear();
    }
}
