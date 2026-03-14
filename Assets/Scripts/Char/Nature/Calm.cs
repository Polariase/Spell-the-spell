using Player;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Diagnostics;

public class Calm : Nature
{
    private static readonly Calm _instance = new();
    public float timeScale;

    private Calm()
    {
        speedScale = 0.95f;
        chantSpeedScale = 2f;
        timeScale = 0.5f;
    }

    public override void OnChantStateChanged(CharController owner, bool isChanting)
    {
        if (owner is not PlayerController)
            return;
        if(isChanting)
        {
            Time.timeScale = timeScale;
            Time.fixedDeltaTime *= timeScale;
        }
        else
        {
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;
        }
    }

    public static Calm Instance => _instance;
}
