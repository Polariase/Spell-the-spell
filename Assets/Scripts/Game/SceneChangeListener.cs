using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;
using MyPool;

public class SceneChangeListener : MonoBehaviour
{
    private PoolManager _poolManager;

    private void Awake()
    {
        _poolManager = PoolManager.Instance;
    }

    void OnEnable()
    {
        SceneManager.activeSceneChanged += OnSceneChanged;
    }

    void OnDisable()
    {
        SceneManager.activeSceneChanged -= OnSceneChanged;
    }

    private void OnSceneChanged(Scene current, Scene next)
    {
        if (next.name == "DreamScene")
        {
            return;
        }
        DOTween.KillAll();
        _poolManager.DeactiveAll();
        GameManager.Instance.ChangeState(GameState.Gameplay);
    }
}
