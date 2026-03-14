using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Modifier : SpellSegment,ISpellModifier
    {
        protected Modifier()
        {
            segmentType = SegmentType.Modifier;
        }

        public virtual int PierceBonus(int lv)
        {
            return 0;
        }
        public virtual int DamageBonus(int lv)
        {
            return 0;
        }
        public virtual float SpeedBonus(int lv)
        {
            return 0f;
        }
        public virtual float DistanceBonus(int lv)
        {
            return 0f;
        }
        public virtual int UseCountBonus(int lv)
        {
            return 0;
        }

        public virtual float SpinSpeedBonus(int lv)
        {
            return 0f;
        }
        public virtual float DamageScale(int lv)
        {
            return 1f;
        }
        public virtual float SpeedScale(int lv)
        {
            return 1f;
        }
        public virtual float DistanceScale(int lv)
        {
            return 1f;
        }
        public virtual float SpinSpeedScale(int lv)
        {
            return 1f;
        }
        public virtual float PierceScale(int lv)
        {
            return 1f;
        }
        public virtual float UseCountScale(int lv)
        {
            return 1f;
        }
        public virtual float CooldownScale(int lv)
        {
            return 1f;
        }

        public virtual int DefaultPriority => 20;
    }
}

