using Player;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    public List<NPCController> npcs = new();

    public void StartGame()
    {
        GameManager.Instance.StartGame();
    }

    public void QuitGame()
    {
        GameManager.Instance.QuitGame();
    }

    public void StartTraining()
    {
        GameManager.Instance.Training();
    }

    public void Start()
    {
        foreach(NPCController npc in npcs)
        {
            npc.LearnAllAvailableSegments();
            npc.CalculateAverageCost();
        }
        PlayerController.Instance.SetInputActive(false);
    }
}
