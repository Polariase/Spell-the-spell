using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Human : Race
{
    public override string Name => "Human";

    public override int BaseHP => 200;

    public override int BaseMP => 200;

    public override float BaseSpeed => 4f;

    public override float RecoverInterval => 1.5f;

    public override void Recover(float time)
    {
        owner.RestoreSP(time);
        recoverTimer += time;
        if (recoverTimer >= RecoverInterval)
        {
            recoverTimer -= RecoverInterval;
            int mpAmount = 3 * (owner.mp.fillAmount < 0.5f ? 2 : 1);
            owner.RestoreMP(mpAmount);
            int hpAmount = 3 * (owner.hp.fillAmount < 0.2f ? 1 : 0);
            if (hpAmount > 0)
                owner.RestoreHP(hpAmount);
        }
    }
}
