using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;


public class CharStat
{
    private float _max;
    private float _current;
    public float fillAmount;
    public float bufferAmount;
    public float decaySpeed = 0.33f;
    public float decayDelay = 0.5f;
    private float _decayTimer;

    //Current,fillAmount,bufferAmount
    public event Action<float, float, float> OnChanged;

    public CharStat(int max)
    {
        _max = max;
        _current = max;
        bufferAmount = fillAmount = 1f;
    }

    public float Current
    {
        get => _current;
        set
        {
            value = Mathf.Clamp(value, 0f, _max);
            if (value == _current)
                return;
            _current = value;
            RefreshAmount();
            Notify();
        }
    }

    public float Max
    {
        get => _max;
        set
        {
            _max = value;
            if (_current > _max) Current = _max;
            RefreshAmount();
            Notify();
        }
    }

    public void RefreshAmount()
    {
        float targetFill = Mathf.Clamp01(_current / _max);
        if (bufferAmount - fillAmount < 0.01f)
            _decayTimer = decayDelay;
        fillAmount = targetFill;
        if (bufferAmount < fillAmount)
        {
            _decayTimer = 0f;
            bufferAmount = targetFill;
        }
    }


    public void UpdateLogic(float deltaTime)
    {
        if (bufferAmount > fillAmount)
        {
            if (_decayTimer > 0)
            {
                _decayTimer -= deltaTime;
            }
            else
            {
                bufferAmount -= decaySpeed * deltaTime;
                if (bufferAmount < fillAmount) bufferAmount = fillAmount;
                Notify();
            }
        }
    }


    public void FullRecovery()
    {
        Current = _max;
    }


    public bool Cost(float amount)
    {
        if (amount > _current) return false;
        Current -= amount;
        return true;
    }

    public bool Cost(float amount, bool forced)
    {
        if (!forced)
        {
            return Cost(amount);
        }
        else
        {
            bool affordable = amount <= _current;
            Current -= amount;
            return affordable;
        }
    }

    public bool Overdraw(float amount, bool forced)
    {
        if (amount <= _current) return Cost(amount, forced);
        else if (bufferAmount * _max < amount)
        {
            if (forced)
                Current -= amount;
            return false;
        }
        Current -= amount;
        return true;
    }

    public void Restore(float amount)
    {
        Current += amount;
    }

    public void Notify()
    {
        OnChanged?.Invoke(Current, fillAmount, bufferAmount);
    }
}
