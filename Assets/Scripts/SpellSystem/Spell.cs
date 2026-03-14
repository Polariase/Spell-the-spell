using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using MyPool;
using System;

namespace SpellSystem
{
    public class Spell
    {
        public string spellName;
        public SpellProductPool pool;
        public CharController caster;
        public Action<SpellProduct> BaseMoveLogic;
        public Action<SpellProduct> ExtraMoveLogic;
        public Trail predictor;
        public Action<SpellProduct> SetParam;
        public Action<IHittable, SpellProduct> AttackLogic;
        public Action<SpellProduct> ReleaseLogic;
        public Func<SpellProduct, bool> ExpireLogic;
        public ElementType elementType;
        public bool spinning;
        public float spinSpeed;
        public float distance;
        public float speed;
        public int pierce;
        public int damage;
        public string arcanaId;
        public int maxUseCount;
        public int useCount;
        public int segmentCount;
        public int mpCost;
        public float cooldown;
        public CooldownTimer timer;


        public bool Cast(Vector3 dest, out bool isDepleted)
        {
            isDepleted = false;

            if (!timer.IsReady) return false;

            if (useCount <= 0)
            {
                isDepleted = true;
                return false;
            }

            GameObject sp = pool.Get(arcanaId);

            if (sp != null)
            {
                sp.GetComponent<SpellProduct>().Init(this, dest);
                sp.SetActive(true);
            }

            timer.Start();
            useCount--;

            if (useCount <= 0)
            {
                isDepleted = true;
            }

            return true;
        }
    }
}
