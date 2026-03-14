using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour, IHittable
{
    public HitResult TakeDamage(in AttackData data)
    {
        return new HitResult
        {
            damageDealt = 0,
            hitCost = 999,
            target = this,
            targetDied = false
        };
    }
}
