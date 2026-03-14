using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class MagicAxe : Arcana
    {
        private static readonly MagicAxe _instance = new();

        public float weakenFrom = 0.3f;
        public float weakenTo = 0.5f;
        public float weakenDuration = 0.5f;

        private MagicAxe()
        {
            id = "molijufu";
            segmentName = "魔力巨斧";
            damage = 24;
            distance = 6f;
            spinSpeed = 1080f;
            speed = 22f;
            cooldown = 1f;
            maxUseCount = 15;
            distanceWeight = -1f;
            speedWeight = 2f;
        }

        public override string GetMechanicDescription()
        {
            return "拥有极高的初始爆发力，但威力会随着<color=yellow>飞行距离</color>迅速衰减";
        }

        public override AttackData BuildAttackData(IHittable target, SpellProduct sp)
        {
            float decayEndTime = weakenFrom + weakenDuration;
            float t = Mathf.InverseLerp(weakenFrom, decayEndTime, sp.lifetime);
            float damageMultiplier = Mathf.Lerp(1f, weakenTo, t);
            int damageToDeal = Mathf.RoundToInt(sp.caller.damage * damageMultiplier);
            return new()
            {
                attacker = sp.gameObject,
                damage = damageToDeal,
                elementType = sp.caller.elementType
            };
        }

        public static MagicAxe Instance { get => _instance; }
    }
}
