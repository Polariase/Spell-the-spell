using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public struct AttackData
{
    public GameObject attacker;
    public int damage;
    public ElementType elementType;
}

public struct HitResult
{
    public int hitCost;
    public float damageDealt;
    public IHittable target;
    public bool targetDied;
}
public interface IHittable
{
    public HitResult TakeDamage(in AttackData data);
}
