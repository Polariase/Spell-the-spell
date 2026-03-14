using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using SpellSystem;
using MyPool;
using UnityEngine.UI;
using EasyTextEffects;
using System;

namespace Player
{
    public class PlayerChantController : MonoBehaviour
    {
        public PlayerController pc;
        public StringBuilder currentInput = new(25);
        public List<SpellSegment> segments = new();
        public GameObject canvas;
        public GameObject spellBox;
        public TextMeshProUGUI chantBox;
        public List<GameObject> texts;
        public TextPool textPool;
        public MagicCircleController circle;
        public float startDelay = 0.1f;
        private bool _inputLocked = false;
        private Coroutine _cooldownCoroutine;
        private bool isAppQuitting = false;

        private void OnApplicationQuit()
        {
            isAppQuitting = true;
        }

        public void StartChant()
        {
            if (!pc.anim.Chant) return;
            canvas.SetActive(true);
            if (_cooldownCoroutine != null) StopCoroutine(_cooldownCoroutine);
            _cooldownCoroutine = StartCoroutine(LockInputRoutine(startDelay));
            Keyboard.current.onTextInput -= ChantInput;
            Keyboard.current.onTextInput += ChantInput;
            pc.playerInput.Player.BackSpace.started -= Revert;
            pc.playerInput.Player.BackSpace.started += Revert;
            pc.nature?.OnChantStateChanged(pc, true);
            circle.SetActive(true);
        }

        public void EndChant()
        {
            if (Keyboard.current != null)
            {
                Keyboard.current.onTextInput -= ChantInput;
            }
            if (pc != null && pc.playerInput != null)
            {
                pc.playerInput.Player.BackSpace.started -= Revert;
            }
            _inputLocked = false;
            if (_cooldownCoroutine != null) StopCoroutine(_cooldownCoroutine);
            if (canvas != null) canvas.SetActive(false);
            if (circle != null && !isAppQuitting) circle.SetActive(false);
            if (pc != null && pc.anim != null)
            {
                pc.anim.SetChant(false);
                pc.nature?.OnChantStateChanged(pc, false);
            }
            ClearSpell();
        }

        public void ClearSpell()
        {
            currentInput.Length = 0;
            if (currentInput.Length != chantBox.text.Length)
                UpdateChantText();
            segments.Clear();
            foreach(GameObject text in texts)
            {
                textPool.Release(text, text.GetComponent<PoolItem>().key);
            }
            texts.Clear();
        }

        private IEnumerator LockInputRoutine(float time)
        {
            _inputLocked = true;
            yield return new WaitForSeconds(time);
            _inputLocked = false;
            _cooldownCoroutine = null;
        }

        public void ChantInput(char c)
        {
            if (!pc.anim.Chant) return;
            if (!_inputLocked && ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')))
                currentInput.Append(char.ToLower(c));
            else if (c == ' ')
            {
                InputToText();
            }
            if (currentInput.Length != chantBox.text.Length)
                UpdateChantText();
        }

        private void InputToText()
        {
            if (currentInput.Length > 0)
            {
                SpellSegment segment = SpellParser.ParseSegment(currentInput.ToString());
                currentInput.Length = 0;
                if(!pc.IsSegmentKnown(segment))
                {
                    segment = Mistake.Instance;
                }
                else if (segment.segmentType != SegmentType.Error && segments.Contains(segment))
                    segment = Duplicate.Instance;
                else if (segment.ConflictGroup != null && segments.Exists(s => s.ConflictGroup == segment.ConflictGroup))
                    segment = Conflict.Instance;
                if (!pc.CostMP(segment, true))
                {
                    if (segment.segmentType == SegmentType.Error)
                        segments.Add(segment);
                    segments.Add(Hollow.Instance);
                    Submit();
                    return;
                }
                segments.Add(segment);
                AppendText(segment.SegmentTypeString(), segment.segmentName);
                UpdateChantText();
            }
        }

        public void AppendText(string key, string content)
        {
            GameObject text = textPool.Get(key);
            text.GetComponent<TextMeshProUGUI>().SetText(content);
            texts.Add(text);
            text.transform.SetParent(spellBox.transform, false);
            text.transform.SetAsLastSibling();
            text.transform.localScale = Vector3.one;
            LayoutRebuilder.ForceRebuildLayoutImmediate(spellBox.GetComponent<RectTransform>());
            text.GetComponent<TextEffect>().Refresh();
        }

        public void Submit()
        {
            if (!pc.anim.Chant) return;
            if (currentInput.Length > 0)
            {
                InputToText();
                return;
            }
            pc.quickSlot.AddSpell(SpellParser.Compose(pc, segments));
            EndChant();
        }

        private void Revert(InputAction.CallbackContext context)
        {
            if (!pc.anim.Chant) return;
            if (currentInput.Length > 0)
            {
                currentInput.Length = 0;
                UpdateChantText();
            }
            else if (segments.Count > 0)
            {
                segments.RemoveAt(segments.Count - 1);
                GameObject lastText = texts[^1];
                texts.RemoveAt(texts.Count - 1);
                textPool.Release(lastText, lastText.GetComponent<PoolItem>().key);
                LayoutRebuilder.ForceRebuildLayoutImmediate(spellBox.GetComponent<RectTransform>());
            }
        }

        private void UpdateChantText()
        {
            if (chantBox.text.Length != currentInput.Length)
            {
                chantBox.SetText(currentInput);
            }
        }

        private void Awake()
        {
            canvas = transform.GetChild(1).gameObject;
            spellBox = canvas.transform.Find("SpellBoxView/SpellBox").gameObject;
            chantBox = canvas.transform.Find("ChantBox").GetComponent<TextMeshProUGUI>();
            texts = new();
            textPool = PoolManager.Instance.text;
        }

        private void Start()
        {
            pc = PlayerController.Instance;
            circle = pc.gameObject.GetComponent<MagicCircleController>();
        }

        private void OnDisable()
        {
            EndChant();
        }
    }
}

