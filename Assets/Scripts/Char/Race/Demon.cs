using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Demon : Race
{
    private bool _isUnbound = false;
    public override string Name => "Demon";

    public override int BaseHP => 150;

    public override int BaseMP => 200;

    public override float BaseSpeed => _isUnbound ? 4f : 3.5f;

    public override float HurtScale => _isUnbound ? 1.5f : 1f;

    public override void Reset()
    {
        _isUnbound = false;
    }

    public override bool TryPreventDeath()
    {
        if (!_isUnbound)
        {
            _isUnbound = true;
            owner.SetInvulnerable(1f);
            int healAmount = (int)(owner.mp.Current / 2f);
            owner.MP = 0;
            owner.RestoreHP(Mathf.Max(1, healAmount));
            owner.visual.SetUnboundMode(true);
            PopupManager.Instance.CreateUnboundPopup(owner.transform.position);
            return true;
        }
        owner.visual.SetUnboundMode(false);
        return false;
    }
}