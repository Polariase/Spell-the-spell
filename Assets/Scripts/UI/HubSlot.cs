using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Player;

public class HubSlot : MonoBehaviour
{
    public Image portrait;
    public TextMeshProUGUI nameText;
    public Button clickBtn;
    public GameObject defeatedMark;

    private NPCController _npc;
    private HubUIManager _manager;

    private void Awake()
    {
        portrait = transform.Find("Portrait").GetComponent<Image>();
        nameText = transform.Find("Name").GetComponent<TextMeshProUGUI>();
        clickBtn = GetComponent<Button>();
        defeatedMark = transform.Find("Defeated").gameObject;
    }

    public void Setup(NPCController npc, HubUIManager manager)
    {
        _npc = npc;
        _manager = manager;
        if (npc.race is Teacher)
        {
            portrait.sprite = SemesterManager.Instance.teacherAvatarConfig.portrait;
        }
        else
            portrait.sprite = npc.sprite.sprite;
        nameText.text = npc.charName;

        if (npc.isDefeatedToday)
        {
            defeatedMark.SetActive(true);
            clickBtn.interactable = false;
            clickBtn.onClick.RemoveAllListeners();
        }
        else
        {
            defeatedMark.SetActive(false);
            clickBtn.interactable = true;
            clickBtn.onClick.RemoveAllListeners();
            clickBtn.onClick.AddListener(() => _manager.ShowDetail(_npc));
        }
    }
}