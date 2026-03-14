using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameBootstrapper
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Execute()
    {
        if (GameSystem.Instance == null)
        {
            GameObject systemPrefab = Resources.Load<GameObject>("GameSystem");

            if (systemPrefab != null)
            {
                Object.Instantiate(systemPrefab);
            }
            else
            {
                Debug.LogError("无法在 Resources 文件夹找到 'GameSystem' 预制体！请检查路径和名字。");
            }
        }
    }
}
