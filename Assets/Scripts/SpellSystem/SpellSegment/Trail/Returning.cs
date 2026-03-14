using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Returning : Trail,IParamSetter
    {
        private static Returning _instance = new();
        private Returning()
        {
            id = "guifan";
            segmentName = "¹é·µ";
            absolute = true;
            educable = 0;
        }

        public override void MoveLogic(SpellProduct sp)
        {
            Vector3 targetPos = sp.caller.caster.transform.position;
            float step = Time.fixedDeltaTime * sp.speed * 1.5f;
            sp.virtualPos = Vector3.MoveTowards(sp.virtualPos, targetPos, step);
            Vector3 diff = targetPos - sp.virtualPos;
            if (diff.sqrMagnitude > 0.01f)
            {
                sp.virtualDir = diff.normalized;
            }
        }

        public void SetParam(SpellProduct sp)
        {
            sp.transform.position = sp.virtualPos = sp.caller.caster.transform.position + sp.virtualDir * sp.distance;
            sp.moveDir = sp.virtualDir = -sp.virtualDir;
        }

        public override bool ExpireLogic(SpellProduct sp)
        {
            return Vector2.Distance(sp.virtualPos, sp.caller.caster.transform.position) < 0.5f;
        }

        public static Returning Instance { get => _instance; }
    }
}


