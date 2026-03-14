using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fairy : Race
{
    public override string Name => "Fairy";

    public override int BaseHP => 100;

    public override int BaseMP => 300;

    public override float BaseSpeed => 4.5f;

    public override void AfterTakeDamage()
    {
        owner.SetInvulnerable(0.2f);
    }
}
