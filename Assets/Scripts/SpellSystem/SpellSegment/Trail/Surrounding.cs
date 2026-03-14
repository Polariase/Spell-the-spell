using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    namespace SpellSystem
    {
        public class Surrounding : Trail, ISpellModifier, IParamSetter
        {
            private static Surrounding _instance = new();
            public float radius = 2f;

            private Surrounding()
            {
                id = "huanrao";
                segmentName = "»·ÈÆ";
                absolute = true;
                educable = 2;
            }

            public override void MoveLogic(SpellProduct sp)
            {
                float angularSpeed = sp.speed / radius;
                float currentAngle = sp.ctx.surroundStartAt + (angularSpeed * sp.lifetime);
                float x = Mathf.Cos(currentAngle) * radius;
                float y = Mathf.Sin(currentAngle) * radius;
                Vector3 newPos = new Vector3(x, y, 0) + sp.caller.caster.transform.position;
                sp.virtualDir = (newPos - sp.virtualPos).normalized;
                sp.virtualPos = newPos;
            }

            float ISpellModifier.DistanceBonus(int lv)
            {
                return 2f * Mathf.PI / (2f - lv / 5f);
            }

            float ISpellModifier.SpeedBonus(int lv)
            {
                return -2f - lv * 0.1f;
            }

            public void SetParam(SpellProduct sp)
            {
                sp.ctx.surroundStartAt = Mathf.Atan2(sp.virtualDir.y, sp.virtualDir.x);
                sp.transform.position = sp.virtualPos = sp.caller.caster.transform.position + 1.5f * sp.virtualDir;
                sp.moveDir = sp.virtualDir = new Vector3(sp.moveDir.y, -sp.moveDir.x, 0).normalized;
            }
            int ISpellModifier.DefaultPriority => 10;

            int ISpellModifier.GetPriority(int value)
            {
                if (value <= 10)
                    return 10;
                else
                    return 30;
            }

            public static Surrounding Instance { get => _instance; }

        }
    }

}

