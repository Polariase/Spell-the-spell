using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hasty : Nature
{
    private static Hasty _instance = new();

    private Hasty()
    {
        speedScale = 1.15f;
        hurtScale = 1.1f;
    }


    public static Hasty Instance => _instance;
}
