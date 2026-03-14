using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SpellSystem; // 引用 NatureType/ElementType

public class CreationUIManager : MonoBehaviour
{
    [Header("数据源")]
    public List<AvatarConfig> allAvatars;

    [Header("UI 组件")]
    public Image avatarDisplay;
    public TextMeshProUGUI raceText;

    public Button leftBtn;
    public Button rightBtn;
    public Button startButton;

    public TMP_InputField nameInput;
    public TMP_Dropdown natureDropdown;
    public TMP_Dropdown elementDropdown;

    private int _currentIndex = 0;

    private void Awake()
    {
        avatarDisplay = transform.Find("Profile").GetComponent<Image>();
        raceText = transform.Find("Profile/Race").GetComponent<TextMeshProUGUI>();
        leftBtn = transform.Find("Profile/Left").GetComponent<Button>();
        rightBtn = transform.Find("Profile/Right").GetComponent<Button>();
        startButton = transform.Find("StartButton").GetComponent<Button>();
        nameInput = transform.Find("NameInput").GetComponent<TMP_InputField>();
        natureDropdown = transform.Find("NatureDropdown").GetComponent<TMP_Dropdown>();
        elementDropdown = transform.Find("ElementDropdown").GetComponent<TMP_Dropdown>();
    }

    private void Start()
    {
        leftBtn.onClick.AddListener(() => SwitchAvatar(-1));
        rightBtn.onClick.AddListener(() => SwitchAvatar(1));
        startButton.onClick.AddListener(OnStartClicked);

        InitDropdown<NatureType>(natureDropdown, (n) => n.ToChinese(), (val) => val != NatureType.Unidentifiable);
        InitDropdown<ElementType>(elementDropdown, (e) => e.ToChinese(),(val) => val != ElementType.Normal && val != ElementType.Dragon);

        UpdateDisplay();
    }

    private void SwitchAvatar(int direction)
    {
        _currentIndex += direction;

        if (_currentIndex >= allAvatars.Count) _currentIndex = 0;
        if (_currentIndex < 0) _currentIndex = allAvatars.Count - 1;

        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (allAvatars.Count == 0) return;

        AvatarConfig current = allAvatars[_currentIndex];

        avatarDisplay.sprite = current.portrait;

        raceText.text = current.race.ToChinese();
    }

    private void OnStartClicked()
    {
        AvatarConfig selectedConfig = allAvatars[_currentIndex];

        string pName = string.IsNullOrEmpty(nameInput.text) ? "Player" : nameInput.text;

        string natureStr = natureDropdown.options[natureDropdown.value].text;
        NatureType selectedNature = EnumExtensions.ParseNature(natureStr);

        string elemStr = elementDropdown.options[elementDropdown.value].text;
        ElementType selectedElement = EnumExtensions.ParseElement(elemStr);

        SemesterManager.Instance.OnPlayerSelectedAvatar(selectedConfig, pName, selectedNature, selectedElement);
    }

    private void InitDropdown<T>(TMP_Dropdown dropdown, Func<T, string> nameSelector, Func<T, bool> filter = null) where T : Enum
    {
        dropdown.ClearOptions();
        List<string> options = new();

        foreach (T val in Enum.GetValues(typeof(T)))
        {
            if (filter != null && !filter(val)) continue;

            string displayName = nameSelector != null ? nameSelector(val) : val.ToString();

            options.Add(displayName);
        }

        dropdown.AddOptions(options);
    }
}