using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using Unity.VisualScripting;
using Player;
using System.Collections;
using UnityEngine.InputSystem;
#if UNITY_EDITOR
using UnityEditor;
#endif

public enum GameState
{
    MainMenu,
    Gameplay,
    Paused,
    Dream,
    Hub
}

public interface IGameplayController
{
    void OnEnterDream();
    void OnExitDream();
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameState CurrentState { get; private set; } = GameState.MainMenu;
    public event Action<GameState> OnStateChanged;
    private IGameplayController _currentSceneController;
    public bool GamePlaying => CurrentState == GameState.Gameplay;
    private PlayerInput _controls;
    private GameState _previousState;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            _controls = new();
            Application.targetFrameRate = -1;

        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        _controls.System.Enable();
        _controls.System.Esc.performed += OnEsc;
    }

    private void OnDisable()
    {
        _controls.System.Esc.performed -= OnEsc;
        _controls.System.Disable();
    }

    public void OnEsc(InputAction.CallbackContext ctx)
    {
        if (PlayerController.Instance != null && !PlayerController.Instance.anim.Chant)
            TogglePause();
    }

    public void TogglePause()
    {
        if (CurrentState == GameState.MainMenu) return;

        if (CurrentState == GameState.Paused)
        {
            ChangeState(_previousState);
        }
        else
        {
            ChangeState(GameState.Paused);
        }
    }

    public void RegisterController(IGameplayController controller)
    {
        _currentSceneController = controller;
        if (CurrentState == GameState.MainMenu) CurrentState = GameState.Gameplay;
    }

    public void UnregisterController(IGameplayController controller)
    {
        if (_currentSceneController == controller)
            _currentSceneController = null;
    }

    public void ChangeState(GameState newState)
    {
        if (CurrentState == newState) return;
        GameState oldState = CurrentState;
        if (newState == GameState.Paused)
        {
            _previousState = oldState;
        }
        CurrentState = newState;
        switch (newState)
        {
            case GameState.Gameplay:
                Time.timeScale = 1f;
                if (oldState == GameState.Dream)
                {
                    HandleWakeUp();
                }
                // 情况 B: 从暂停恢复 -> 仅恢复输入，不要重置场景
                else if (oldState == GameState.Paused)
                {
                    HandleUnpause();
                }
                break;

            case GameState.Paused:
                Time.timeScale = 0f;
                HandlePause();
                break;

            case GameState.Dream:
                Time.timeScale = 1f;
                if (oldState == GameState.Gameplay || oldState == GameState.Hub)
                {
                    HandleEnterDream();
                }
                // 情况 B: 从暂停恢复 -> 仅恢复输入
                else if (oldState == GameState.Paused)
                {
                    HandleUnpause();
                }
                break;
            case GameState.MainMenu:
                Time.timeScale = 1f;
                HandleReturnToMenu();
                break;
            case GameState.Hub:
                Time.timeScale = 1f;
                break;
        }
        Debug.Log($"[GameManager] State Changed to: {newState}");
        OnStateChanged?.Invoke(newState);
    }

    private void HandleEnterDream()
    {
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.SetInputActive(false);
        }

        if (_currentSceneController != null)
        {
            _currentSceneController.OnEnterDream();
        }

        StartCoroutine(LoadDreamSceneAsync());
    }

    private IEnumerator LoadDreamSceneAsync()
    {
        Scene dreamScene = SceneManager.GetSceneByName("DreamScene");
        if (!dreamScene.isLoaded)
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("DreamScene", LoadSceneMode.Additive);
            while (!asyncLoad.isDone) yield return null;
            dreamScene = SceneManager.GetSceneByName("DreamScene");
        }

        SceneManager.SetActiveScene(dreamScene);
        if (DreamManager.Instance != null)
        {
            DreamManager.Instance.OnEnterDream();
        }
    }

    private void HandleWakeUp()
    {
        if (DreamManager.Instance != null) DreamManager.Instance.OnExitDream();

        if (_currentSceneController != null)
        {
            _currentSceneController.OnExitDream();
        }

        if (PlayerController.Instance != null) PlayerController.Instance.SetInputActive(true);

        SceneManager.SetActiveScene(SceneManager.GetSceneAt(0));
    }

    private void HandlePause()
    {
        if (PlayerController.Instance != null) PlayerController.Instance.SetInputActive(false);
    }

    private void HandleUnpause()
    {
        if (CurrentState == GameState.Gameplay)
        {
            if (PlayerController.Instance != null)
                PlayerController.Instance.SetInputActive(true);
        }
    }

    private void HandleReturnToMenu()
    {
        _currentSceneController = null;
        SceneManager.LoadScene("EntryScene");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        Debug.Log("Game is Exiting...");
    }

    public void Training()
    {
        SceneManager.LoadScene("TrainingScene");
    }

    public void Entry()
    {
        SceneManager.LoadScene("EntryScene");
    }

    public void StartGame()
    {
        SceneManager.LoadScene("CombatScene");
    }
}