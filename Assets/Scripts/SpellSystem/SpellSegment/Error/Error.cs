using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Error : SpellSegment, ISpellModifier
    {
        protected Error() 
        {
            segmentType = SegmentType.Error;
            maxLevel = 0;
            educable = 0;
        }

        public virtual float DamageScale(int lv)
        {
            return 0.9f;
        }
        public virtual float SpeedScale(int lv)
        {
            return 0.9f;
        }
        public virtual float DistanceScale(int lv)
        {
            return 0.9f;
        }
        public virtual float SpinSpeedScale(int lv)
        {
            return 0.9f;
        }
        public virtual float UseCountScale(int lv)
        {
            return 0.9f;
        }
        public virtual float CooldownScale(int lv)
        {
            return 1.1f;
        }

        public virtual int DefaultPriority => 0;
    }
}


