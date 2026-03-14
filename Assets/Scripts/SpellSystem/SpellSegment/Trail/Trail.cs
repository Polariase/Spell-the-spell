using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Trail : SpellSegment
    {
        public bool absolute;
        public float expansion = 1f;
        protected Trail()
        {
            segmentType = SegmentType.Trail;
            absolute = false;
        }

        public override string ConflictGroup => absolute ? "AbsoluteTrail" : null;

        public virtual void MoveLogic(SpellProduct sp)
        {
            Debug.Log("Base Trail MoveLogic");
        }

        public virtual float EffectiveDistanceScale => 1f;

        public virtual bool PredictHit(Spell spell, LayerMask mask, Transform target, out Vector3 dest)
        {
            Vector3 startPos = spell.caster.transform.position;
            Vector3 targetPos = target.position;
            float dist = Vector3.Distance(startPos, targetPos);
            dest = Vector3.zero;

            if (dist > spell.distance * 0.9f)
            {
                return false;
            }

            Vector3 dir = (targetPos - startPos).normalized;

            float radius = 0.3f * expansion;

            RaycastHit2D hit = Physics2D.CircleCast(
                startPos + dir * 0.5f,
                radius,
                dir,
                dist,
                mask
            );
            if (hit.transform == target)
            {
                dest = targetPos;
                return true;
            }
            else
                return false;
        }

        public virtual bool ExpireLogic(SpellProduct sp)
        {
            return sp.distance <= 0;
        }
    }
}


