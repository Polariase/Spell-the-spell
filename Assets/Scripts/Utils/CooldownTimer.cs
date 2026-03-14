using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CooldownTimer
{
    public float cooldownTime;
    private float _expiryTime;

    public CooldownTimer(float duration)
    {
        cooldownTime = duration;
    }

    public CooldownTimer() { }

    public void ReduceTime(float amount)
    {
        _expiryTime -= amount;
    }

    public void ClearTimer()
    {
        _expiryTime = 0f;
    }

    public void Start()
    {
        _expiryTime = Time.time + cooldownTime;
    }

    public bool IsReady => Time.time >= _expiryTime;

    public float Remaining => Mathf.Max(0, _expiryTime - Time.time);

    public float Progress
    {
        get
        {
            if (IsReady) return 1f;
            if (cooldownTime <= 0) return 1f;
            return 1f - (Remaining / cooldownTime);
        }
    }
}
