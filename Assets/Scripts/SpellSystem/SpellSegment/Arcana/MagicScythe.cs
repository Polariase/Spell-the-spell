using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class MagicScythe : Arcana
    {
        private static MagicScythe _instance = new();

        public float damageScaleBonusPerStack = 0.01f;

        private MagicScythe()
        {
            id = "moliliandao";
            segmentName = "魔力镰刀";
            distance = 17f;
            damage = 16;
            spinSpeed = 1080f;
            cooldown = 0.5f;
            speed = 14f;
            maxUseCount = 30;
            spinSpeedWeight = 1.25f;
            speedWeight = 0.7f;
            distanceWeight = 1.5f;
        }

        public override string GetMechanicDescription()
        {
            return "通过<color=#BA55D3>旋转</color>积攒动能，持续旋转将大幅提升单次攻击的威力";
        }

        public override AttackData BuildAttackData(IHittable target, SpellProduct sp)
        {
            int stack = Mathf.FloorToInt(Mathf.Abs(sp.spinSpeed * sp.lifetime / 90f));
            if (stack > 100) stack = 100;
            int damageToDeal = Mathf.RoundToInt(sp.caller.damage * (1f + damageScaleBonusPerStack * stack));
            return new()
            {
                attacker = sp.gameObject,
                damage = damageToDeal,
                elementType = sp.caller.elementType
            };
        }

        public static MagicScythe Instance { get => _instance; }
    }
}

