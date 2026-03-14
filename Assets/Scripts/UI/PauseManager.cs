using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenu;

    private void OnEnable()
    {
        GameManager.Instance.OnStateChanged += HandleStateChange;
    }

    private void OnDisable()
    {
        GameManager.Instance.OnStateChanged -= HandleStateChange;
    }

    private void HandleStateChange(GameState state)
    {
        if (state == GameState.Paused)
            pauseMenu.SetActive(true);
        else if(pauseMenu.activeSelf)
            pauseMenu.SetActive(false);
    }

    public void ResumeGame()
    {
        GameManager.Instance.TogglePause();
    }

    public void QuitToMainMenu()
    {
        GameManager.Instance.ChangeState(GameState.MainMenu);
    }

    private void Awake()
    {
        pauseMenu = transform.Find("PauseMenu").gameObject;
        pauseMenu.SetActive(false);
    }
}
