using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SpellSystem
{
    public class MagicShield : Arcana
    {
        private static readonly MagicShield _instance = new();
        private MagicShield()
        {
            id = "mofadun";
            segmentName = "魔法盾";
            distance = 20f;
            speed = 10f;
            pierce = 1;
            damage = 7;
            maxUseCount = 30;
        }

        public override AttackData BuildAttackData(IHittable target, SpellProduct sp)
        {
            int damageToDeal = sp.caller.damage;

            if (target is SpellProduct)
            {
                damageToDeal *= 3;
            }

            return new()
            {
                attacker = sp.gameObject,
                damage = damageToDeal,
                elementType = sp.caller.elementType
            };
        }

        public override string GetMechanicDescription()
        {
            return "经久耐用，对咒弹造成<color=orange>毁灭性打击</color>";
        }

        public static MagicShield Instance { get => _instance; }
    }

}

