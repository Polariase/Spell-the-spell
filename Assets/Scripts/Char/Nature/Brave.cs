using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Brave : Nature
{
    private static Brave _instance = new();

    private Brave()
    {
        speedScale = 0.9f;
    }

    public override bool TryCost(CharStat stat, float cost, bool forced)
    {
        return stat.Overdraw(cost, forced);
    }

    public static Brave Instance => _instance;
}
