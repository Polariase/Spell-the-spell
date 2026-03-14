using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Careful : Nature
{
    private static Careful _instance = new();

    private Careful()
    {
        damageScale = 0.9f;
        hurtScale = 0.85f;
    }

    public static Careful Instance => _instance;
}
