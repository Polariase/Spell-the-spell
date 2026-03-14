using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teacher : Race
{
    private bool _isUnbound = false;

    public override string Name => "Teacher";

    public override int BaseHP => 3000;

    public override int BaseMP => 600;

    public override float BaseSpeed => _isUnbound ? 6f : 5f;

    public override float RecoverInterval => _isUnbound ? 1f : 1.5f;

    public override float HurtScale => _isUnbound ? 0.7f : 0.9f;

    public override void Reset()
    {
        _isUnbound = false;
    }

    public override void AfterTakeDamage()
    {
        owner.SetInvulnerable(0.2f);
    }

    public override void Recover(float time)
    {
        owner.RestoreSP(time);
        recoverTimer += time;
        if (recoverTimer >= RecoverInterval)
        {
            recoverTimer -= RecoverInterval;
            int mpAmount = 7 * (owner.mp.fillAmount < 0.5f ? 2 : 1);
            owner.RestoreMP(mpAmount);
            int hpAmount = 7 * (owner.hp.fillAmount < 0.5f ? 1 : 0);
            if (hpAmount > 0)
                owner.RestoreHP(hpAmount);
        }
    }

    public override bool TryPreventDeath()
    {
        if (!_isUnbound)
        {
            _isUnbound = true;
            owner.SetInvulnerable(1f);
            owner.hp.FullRecovery();
            owner.mp.FullRecovery();
            owner.visual.SetUnboundMode(true);
            PopupManager.Instance.CreateUnboundPopup(owner.transform.position);
            return true;
        }
        owner.visual.SetUnboundMode(false);
        return false;
    }
}
