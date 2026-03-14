using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.XR;

namespace SpellSystem
{
    public class Teleport : Arcana,IParamSetter
    {
        private static readonly Teleport _instance = new();

        private Teleport()
        {
            id = "chuansong";
            segmentName = "传送";
            distance = 12f;
            speed = 35f;
            cooldown = 8f;
            maxUseCount = 8;
            damage = 0;
            educable = 2;
        }

        public override string GetMechanicDescription()
        {
            return "瞬间移动，<color=yellow>无视障碍物</color>";
        }

        protected override void ProcessResult(SpellProduct sp, HitResult result)
        {
            IHittable target = result.target;
            if (target is CharController)
            {
                sp.pierce = -1;
            }
            else if (target is SpellProduct)
            {
                sp.pierce -= result.hitCost;
            }
        }

        public override void ReleaseLogic(SpellProduct sp)
        {
            if (sp.end != SpellProduct.EndMode.Crash)
            {
                if (NavMesh.SamplePosition(sp.transform.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                {
                    sp.caller.caster.rb.velocity = Vector2.zero;
                    sp.caller.caster.transform.position = hit.position;
                    sp.ctx.deactivated = true;
                }
            }
            base.ReleaseLogic(sp);
        }

        public void SetParam(SpellProduct sp)
        {
            sp.ctx.deactivated = false;
        }

        public static Teleport Instance { get => _instance; }
    }
}
