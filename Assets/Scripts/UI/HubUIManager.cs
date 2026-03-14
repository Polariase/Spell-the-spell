using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Player;
using SpellSystem;

public class HubUIManager : MonoBehaviour
{
    [Header("列表部分")]
    public Transform Grid;
    public GameObject slotPrefab;

    [Header("详情面板部分")]
    public GameObject detailPopup;
    public Image detailPortrait;
    public TextMeshProUGUI detailName;
    public TextMeshProUGUI detailRace;
    public TextMeshProUGUI detailNature;
    public TextMeshProUGUI detailElement;
    public TextMeshProUGUI detailDifficulty;
    public Button challengeButton;
    public Button closeButton;
    public Button maskButton;
    public Button skipButton;
    public TextMeshProUGUI skipButtonText;
    public TextMeshProUGUI dayTitleText;

    private NPCController _selectedNPC;
    private List<HubSlot> _slots = new();

    private void Start()
    {
        closeButton.onClick.AddListener(CloseDetail);
        maskButton.onClick.AddListener(CloseDetail);
        challengeButton.onClick.AddListener(OnChallengeClicked);
        skipButton.onClick.AddListener(OnSkipDayClicked);
        detailPopup.SetActive(false);
    }

    private void OnEnable()
    {
        RefreshRoster();
        UpdateDayText();
    }

    private void OnDisable()
    {
        CloseDetail();
    }

    private void OnSkipDayClicked()
    {
        if (SemesterManager.Instance.currentDay >= 7)
        {
            skipButton.interactable = false;
            skipButton.GetComponent<Image>().color = Color.red;
            skipButtonText.text = "想逃?";
            skipButtonText.color = Color.red;
            return;
        }
        SemesterManager.Instance.OnSkipDayClicked();
    }

    private void RefreshRoster()
    {
        if (SemesterManager.Instance == null) return;
        List<NPCController> classmates = SemesterManager.Instance.classmates;

        while (_slots.Count < classmates.Count)
        {
            GameObject obj = Instantiate(slotPrefab, Grid);
            HubSlot slot = obj.GetComponent<HubSlot>();
            _slots.Add(slot);
        }

        for (int i = 0; i < _slots.Count; i++)
        {
            if (i < classmates.Count)
            {
                _slots[i].gameObject.SetActive(true);
                _slots[i].Setup(classmates[i], this);

                _slots[i].gameObject.name = $"Slot_{i}";
            }
            else
            {
                _slots[i].gameObject.SetActive(false);
            }
        }
    }

    private void UpdateDayText()
    {
        if (SemesterManager.Instance != null && dayTitleText != null)
        {
            int day = SemesterManager.Instance.currentDay;
            string daySuffix = day switch
            {
                1 => "<color=#7FFFD4>仙布着急</color>",
                <= 3 => "<color=orange>再玩</color><color=yellow>几天</color>",
                <= 6 => "<color=#FFD700>★升华★</color>",
                7 => "<color=red>考试日!</color>",
                _ => "<color=red>补考!!</color>"
            };
            dayTitleText.text = $"第 {day} 天\n{daySuffix}";
        }
    }

    public void ShowDetail(NPCController npc)
    {
        _selectedNPC = npc;

        if (npc.race is Teacher)
        {
            detailPortrait.sprite = SemesterManager.Instance.teacherAvatarConfig.portrait;
        }
        else
        {
            detailPortrait.sprite = npc.sprite.sprite;
        }
        detailName.text = npc.charName;

        detailRace.text = $"{npc.raceType.ToChinese()}";

        detailNature.text = $"{npc.natureType.ToChinese()}";

        detailElement.text = $"{npc.majorType.ToChinese()}";

        detailDifficulty.text = $"{GetDifficultyText(npc.difficulty)}";

        detailPopup.SetActive(true);
    }

    public void CloseDetail()
    {
        detailPopup.SetActive(false);
        _selectedNPC = null;
    }

    private void OnChallengeClicked()
    {
        if (_selectedNPC != null)
        {
            SemesterManager.Instance.SelectOpponent(_selectedNPC);
        }
    }

    private string GetDifficultyText(float diff)
    {
        if (diff < 1.1f) return "<color=green>看起来很好欺负</color>";
        if (diff < 1.5f) return "<color=white>需要认真对待</color>";
        if (diff < 2f) return "<color=yellow>不是无法战胜</color>";
        if (diff < 2.9f) return "<color=orange>能赢吗?会赢吧?</color>";
        return "<color=red>拼尽全力也无法战胜</color>";
    }
}