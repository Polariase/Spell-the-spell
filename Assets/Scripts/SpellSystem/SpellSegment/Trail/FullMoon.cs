using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class FullMoon : Trail, ISpellModifier, IParamSetter
    {
        private static FullMoon _instance = new();

        private FullMoon()
        {
            id = "manyue";
            segmentName = "ÂúÔÂ";
            absolute = true;
        }

        public Vector2 CalculateCircularPosition(Vector2 center, Vector2 startPos, float speed, float radius)
        {
            Vector2 radiusVector = startPos - center;
            float angularSpeed = speed / radius;
            float deltaAngle = angularSpeed * Time.fixedDeltaTime;

            float cos = Mathf.Cos(deltaAngle);
            float sin = Mathf.Sin(deltaAngle);

            Vector2 newRadiusVector = new(
                radiusVector.x * cos - radiusVector.y * sin,
                radiusVector.x * sin + radiusVector.y * cos
            );
            return center + newRadiusVector.normalized * radius;
        }

        public override void MoveLogic(SpellProduct sp)
        {
            Vector3 newPos = CalculateCircularPosition(sp.dest, sp.virtualPos, sp.speed, sp.ctx.radius);
            sp.virtualDir = (newPos - sp.virtualPos).normalized;
            sp.virtualPos = newPos;
        }

        public override bool PredictHit(Spell spell, LayerMask mask, Transform target, out Vector3 dest)
        {
            dest = Vector3.zero;
            Vector3 startPos = spell.caster.transform.position;
            Vector3 targetPos = target.position;
            Vector3 toTarget = (targetPos - startPos).normalized;
            startPos += 0.5f * toTarget;
            targetPos += 0.2f * toTarget;
            Vector3 midPoint = (startPos + targetPos) * 0.5f;

            float dist = Vector3.Distance(startPos, targetPos);
            float radius = dist * 0.5f;
            float pathLength = Mathf.PI * radius;

            if (spell.distance * 0.9f < pathLength)
            {
                return false;
            }

            Collider2D hit = Physics2D.OverlapCircle(midPoint, radius, mask);

            if (hit == null || hit.transform != target)
            {
                return false;
            }

            dest = midPoint;
            return true;
        }

        float ISpellModifier.DistanceScale(int lv)
        {
            return Mathf.PI / (2f - lv / 5f);
        }


        public void SetParam(SpellProduct sp)
        {
            SpellRuntimeContext ctx = sp.ctx;
            ctx.radius = (sp.dest - (Vector2)sp.transform.position).magnitude;
            if (ctx.radius < 1f)
            {
                sp.dest = sp.gameObject.transform.position + sp.virtualDir * 1f;
                ctx.radius = 1f;
            }
            sp.moveDir = new Vector3(sp.moveDir.y, -sp.moveDir.x, 0);
        }

        public override float EffectiveDistanceScale => 0.6366f;

        int ISpellModifier.DefaultPriority => 20;

        public static FullMoon Instance { get => _instance; }

    }
}
