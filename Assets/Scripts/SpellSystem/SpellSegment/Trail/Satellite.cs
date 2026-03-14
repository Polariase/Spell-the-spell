using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Satellite : Trail, ISpellModifier, IParamSetter
    {
        private static Satellite _instance = new();
        private float radius = 1f;
        public float angularSpeed = Mathf.Deg2Rad * 360f;

        private Satellite()
        {
            id = "weixing";
            segmentName = "ÎÀĞÇ";
            expansion = 2f;
        }

        public override void MoveLogic(SpellProduct sp)
        {
            if (!sp.ctx.phaseSet)
            {
                sp.ctx.initialPhase = Mathf.Atan2(-sp.virtualDir.y, -sp.virtualDir.x);
                sp.ctx.satelliteOffset = sp.virtualDir * radius;
                sp.ctx.phaseSet = true;
            }
            float currentAngle = sp.ctx.initialPhase + (angularSpeed * sp.lifetime);
            float x = Mathf.Cos(currentAngle) * radius;
            float y = Mathf.Sin(currentAngle) * radius;
            Vector3 offset = new Vector3(x, y, 0) + sp.ctx.satelliteOffset;
            sp.offset += offset;
        }

        public override float EffectiveDistanceScale => 0.9f;

        float ISpellModifier.DistanceBonus(int lv)
        {
            return 3f + lv * 0.5f;
        }

        int ISpellModifier.DefaultPriority => 10;

        public void SetParam(SpellProduct sp)
        {
            sp.ctx.phaseSet = false;
        }

        public static Satellite Instance { get => _instance; }

    }
}

