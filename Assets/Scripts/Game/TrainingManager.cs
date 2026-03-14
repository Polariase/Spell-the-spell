using Player;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TrainingManager : MonoBehaviour, IGameplayController
{
    public PlayerController pc;
    public GameObject worldRoot;
    private float _timer;
    public void Start()
    {
        worldRoot = GameObject.FindWithTag("WorldRoot");
        GameManager.Instance.RegisterController(this);
        NPCController[] npcs = GameObject.FindObjectsOfType<NPCController>();
        foreach(var npc in npcs)
        {
            npc.LearnAllAvailableSegments();
        }
        pc = PlayerController.Instance;
        pc.LearnAllSegments();
        pc.exp = 99999;
        HUDManager.Instance.Setup(pc);
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= 3f)
        {
            _timer = 0f;
            pc.hp.FullRecovery();
            pc.mp.FullRecovery();
            pc.sp.FullRecovery();
        }
        if (pc.CanAct && Keyboard.current.mKey.wasPressedThisFrame)
        {
            GameManager.Instance.ChangeState(GameState.Dream);

        }
    }

    public void OnEnterDream()
    {
        worldRoot.SetActive(false);
    }

    public void OnExitDream()
    {
        worldRoot.SetActive(true);
        HUDManager.Instance.Setup(pc);
    }
}
