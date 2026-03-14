using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instance { get; private set; }

    [Header("UI 组件")]
    public GameObject panelRoot;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI scoreText;
    public Button returnMenuButton;

    private void Awake()
    {
        Instance = this;
        panelRoot.SetActive(false);
        returnMenuButton.onClick.AddListener(OnReturnMenuClicked);
    }

    public void Show(float score, bool isPassed)
    {
        panelRoot.SetActive(true);

        if (isPassed)
        {
            titleText.text = "通过";
            titleText.color = Color.green;
        }
        else
        {
            titleText.text = "挂科";
            titleText.color = Color.red;
        }

        scoreText.text = $"最终得分: {Mathf.FloorToInt(score)}\n{(score >= 60 ? "不过如此" : "凉凉")}";
    }

    private void OnReturnMenuClicked()
    {
        GameManager.Instance.ChangeState(GameState.MainMenu);
    }
}