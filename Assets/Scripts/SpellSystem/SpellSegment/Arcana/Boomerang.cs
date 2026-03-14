using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SpellSystem
{
    public class Boomerang : Arcana,IParamSetter
    {
        private static Boomerang _instance = new();
        private Boomerang()
        {
            id = "feiqufeilai";
            segmentName = "飞去飞来";
            distance = 6f;
            speed = 18f;
            damage = 16;
            cooldown = 5f;
            speedWeight = 1.5f;
            distanceWeight = 0.7f;
            maxUseCount = 35;
        }

        protected override bool CanAttack(SpellProduct sp)
        {
            return sp.pierce > 0 || !sp.ctx.isReturning;
        }

        protected override bool IsExhausted(SpellProduct sp)
        {
            return sp.pierce < 0 && !sp.ctx.isReturning;
        }

        public override void ReleaseLogic(SpellProduct sp)
        {
            SpellRuntimeContext ctx = sp.ctx;
            if (ctx.isReturning)
            {
                ctx.isReturning = false;
                base.ReleaseLogic(sp);
                sp.caller.timer.ReduceTime(cooldown * 4f);
            }
            else
            {
                sp.ready = true;
                sp.BaseMoveLogic = Returning.Instance.MoveLogic;
                sp.ExpireLogic = Returning.Instance.ExpireLogic;
                sp.pierce = sp.caller.pierce;
                ctx.isReturning = true;
            }

        }

        public override string GetMechanicDescription()
        {
            return "生命周期结束后重置穿刺次数并飞回，飞回的弹速加快，成功回收时<color=yellow>立刻减少大量冷却</color>";
        }

        public void SetParam(SpellProduct sp)
        {
            sp.ctx.isReturning = false;
        }

        public static Boomerang Instance { get => _instance; }
    }
}


