using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Timid : Nature
{
    private static Timid _instance = new();

    private Timid()
    {
        speedScale = 1.15f;
        damageScale = 0.9f;
    }

    public static Timid Instance => _instance;
}
