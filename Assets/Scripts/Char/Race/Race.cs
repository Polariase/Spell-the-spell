using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum RaceType
{
    Human,
    Fairy,
    Demon,
    Teacher
}

public abstract class Race
{
    protected CharController owner;

    public abstract string Name { get; }
    public abstract int BaseHP { get; }
    public abstract int BaseMP { get; }
    public abstract float BaseSpeed { get; }
    public virtual float RecoverInterval => 2f;
    public virtual float CurrentSpeed => BaseSpeed;
    public virtual float HurtScale => 1f;

    protected float recoverTimer;

    public virtual void Injection(CharController character)
    {
        owner = character;
        float lvScale = 1f + (character.charLv - 1) * 0.1f;
        owner.hp.Max = Mathf.RoundToInt(BaseHP * lvScale);
        owner.hp.Current = owner.hp.Max;
        owner.mp.Max = Mathf.RoundToInt(BaseMP * lvScale);
        owner.mp.Current = owner.mp.Max;
        owner.sp.Current = owner.sp.Max;
    }

    public virtual void Recover(float time)
    {
        owner.RestoreSP(time);
        recoverTimer += time;
        if (recoverTimer >= RecoverInterval)
        {
            recoverTimer -= RecoverInterval;
            int amount = 3 * (owner.mp.fillAmount < 0.5f ? 2 : 1);
            owner.RestoreMP(amount);
        }
    }

    public virtual void Reset() { }

    public virtual void AfterTakeDamage() { }

    public virtual bool TryPreventDeath() { return false; }
}
