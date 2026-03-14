using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unidentifiable : Nature
{
    private static Unidentifiable _instance = new();

    private Unidentifiable()
    {
        speedScale = 1.2f;
        hurtScale = 0.9f;
        damageScale = 1.25f;
        chantSpeedScale = 1.1f;
    }


    public static Unidentifiable Instance => _instance;
}
