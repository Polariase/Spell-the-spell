using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class MagicTrident : Arcana
    {
        private static MagicTrident _instance = new();

        private int rewardForPierce = 2;

        private MagicTrident()
        {
            id = "molisanchaji";
            segmentName = "魔力三叉戟";
            distance = 20f;
            speed = 26f;
            damage = 18;
            maxUseCount = 25;
            cooldown = 0.4f;
            pierce = 1;
            spinning = false;
        }

        protected override float PierceGrowth => 0.4f;

        protected override void ProcessResult(SpellProduct sp, HitResult result)
        {
            if (!result.targetDied)
                sp.pierce -= result.hitCost + (sp.pierce > 0 ? sp.pierce : 0);
        }

        public override AttackData BuildAttackData(IHittable target, SpellProduct sp)
        {
            int pierceCount = sp.pierce > 0 ? sp.pierce : 0;
            int damageToDeal = sp.caller.damage + pierceCount * rewardForPierce;
            return new()
            {
                attacker = sp.gameObject,
                damage = damageToDeal,
                elementType = sp.caller.elementType
            };
        }

        public override string GetMechanicDescription()
        {
            return "未消耗的<color=white>穿透次数</color>将转化为额外的<color=red>猛击伤害</color>";
        }

        public static MagicTrident Instance { get => _instance; }
    }

}
