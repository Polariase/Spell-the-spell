using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hardy : Nature
{
    private static Hardy _instance = new();

    private Hardy()
    {
        speedScale = 1.05f;
    }

    public static Hardy Instance => _instance;
}
