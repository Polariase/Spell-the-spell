using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum NatureType
{
    Hardy,
    Brave,
    Calm,
    Careful,
    Hasty,
    Timid,
    Unidentifiable
}

public class Nature
{
    public float speedScale = 1f;

    public float hurtScale = 1f;

    public float damageScale = 1f;

    public float chantSpeedScale = 1f;

    public virtual bool TryCost(CharStat stat, float cost, bool forced)
    {
        return stat.Cost(cost, forced);
    }

    public virtual void OnChantStateChanged(CharController owner, bool isChanting) { }
}
