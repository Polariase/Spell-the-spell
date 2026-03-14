using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Perfect : Modifier
    {
        private static Perfect _instance = new();

        private Perfect()
        {
            id = "wanmei";
            segmentName = "ÍêÃÀ";
            cost = 0;
            educable = 0;
        }

        public void PerfectModifier(Spell spell)
        {
            ((ISpellModifier)Instance).ModifySpell(spell, 0);
        }

        public override int DefaultPriority => 666;


        public override float PierceScale(int lv)
        {
            return 1.1f;
        }

        public override float DamageScale(int lv)
        {
            return 1.1f;
        }

        public override float DistanceScale(int lv)
        {
            return 1.1f;
        }

        public override float SpeedScale(int lv)
        {
            return 1.1f;
        }

        public override float SpinSpeedScale(int lv)
        {
            return 1.1f;
        }

        public override float CooldownScale(int lv)
        {
            return 0.9f;
        }

        public override float UseCountScale(int lv)
        {
            return 1.1f;
        }

        public static Perfect Instance { get => _instance; }
    }
}

