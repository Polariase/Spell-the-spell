using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Snake : Trail, ISpellModifier
    {
        private static Snake _instance = new();

        private Snake()
        {
            id = "shexing";
            segmentName = "ÉßÐÐ";
            expansion = 2f;
        }

        public override void MoveLogic(SpellProduct sp)
        {
            Vector2 right = new(-sp.virtualDir.y, sp.virtualDir.x);

            float frequency = 2.5f + 0.1f * sp.speed;

            float amplitude = 0.7f;
            float waveHeight = Mathf.Sin(frequency * Mathf.PI * sp.lifetime) * amplitude;

            sp.offset += (Vector3)(right * waveHeight);
        }

        public override float EffectiveDistanceScale => 0.85f;

        float ISpellModifier.DistanceScale(int lv)
        {
            return 1.5f + (lv * 0.2f);
        }

        float ISpellModifier.SpeedScale(int lv)
        {
            return 0.7f;
        }

        int ISpellModifier.DefaultPriority => 20;

        int ISpellModifier.GetPriority(int value)
        {
            if (value <= 0)
                return 0;
            else
                return 20;
        }

        public static Snake Instance { get => _instance; }

    }

}
