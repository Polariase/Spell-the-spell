using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SpellSystem
{
    public class Arcana : SpellSegment
    {
        protected float distance;
        protected int damage;
        protected float cooldown;
        protected float speed;
        protected float spinSpeed;
        protected int pierce;
        protected int maxUseCount;

        public bool spinning;
        public float distanceWeight;
        public float speedWeight;
        public float spinSpeedWeight;

        public static readonly float BasePierce = 1;
        public static readonly float BaseUseCount = 60;
        public static readonly float BaseSpinSpeed = 720f;
        public static readonly float BaseDamage = 10;
        public static readonly float BaseDistance = 15f;
        public static readonly float BaseSpeed = 20f;
        public static readonly float BaseCooldown = 0.3f;

        public override string ConflictGroup => "Arcana";
        protected virtual float DamageGrowth => 0.1f;
        protected virtual float SpeedGrowth => 0.06f;
        protected virtual float CooldownReduction => 0.05f;
        protected virtual float PierceGrowth => 0f;
        protected virtual float DistanceGrowth => 0.06f;
        protected virtual float SpinSpeedGrowth => 0.1f;
        protected virtual float UseCountGrowth => 0.05f;

        public int GetDamage(int lv)
        {
            return Mathf.RoundToInt(damage * (1f + DamageGrowth * lv));
        }

        public float GetDistance(int lv)
        {
            return distance * (1f + DistanceGrowth * lv);
        }

        public float GetSpeed(int lv)
        {
            return speed * (1f + SpeedGrowth * lv);
        }

        public float GetSpinSpeed(int lv)
        {
            return spinSpeed * (1f + SpinSpeedGrowth * lv);
        }

        public int GetPierce(int lv)
        {
            return pierce + Mathf.FloorToInt(PierceGrowth * lv);
        }

        public int GetUseCount(int lv)
        {
            return Mathf.RoundToInt(maxUseCount * (1f + UseCountGrowth * lv));
        }

        public float GetCooldown(int lv)
        {
            float value = cooldown * (1f - CooldownReduction * lv);
            return value > 0.05f ? value : 0.05f;
        }

        protected Arcana()
        {
            segmentType = SegmentType.Arcana;
            distance = BaseDistance;
            damage = (int)BaseDamage;
            speed = BaseSpeed;
            spinning = true;
            spinSpeed = BaseSpinSpeed;
            pierce = 0;
            maxUseCount = (int)BaseUseCount;
            cooldown = BaseCooldown;
            distanceWeight = 1f;
            speedWeight = 1f;
            spinSpeedWeight = 0f;
        }

        public void AttackLogic(IHittable target, SpellProduct sp)
        {
            if (target == null)
                return;
            if (CanAttack(sp))
            {
                AttackData data = BuildAttackData(target, sp);
                data.damage = Mathf.RoundToInt(data.damage * sp.caller.caster.nature?.damageScale ?? 1);
                HitResult result = target.TakeDamage(data);
                ProcessResult(sp, result);
            }
            if (IsExhausted(sp))
            {
                sp.end = SpellProduct.EndMode.Hit;
                sp.Free();
            }
        }

        protected virtual bool CanAttack(SpellProduct sp)
        {
            return sp.pierce >= 0;
        }

        protected virtual bool IsExhausted(SpellProduct sp)
        {
            return sp.pierce < 0;
        }

        protected virtual void ProcessResult(SpellProduct sp, HitResult result)
        {
            sp.pierce -= result.hitCost;
        }

        public virtual AttackData BuildAttackData(IHittable target, SpellProduct sp)
        {
            return new()
            {
                attacker = sp.gameObject,
                damage = sp.caller.damage,
                elementType = sp.caller.elementType
            };
        }

        public virtual string GetMechanicDescription()
        {
            return ""; // 默认为空，普通的 Arcana 可能没有特殊机制
        }

        public virtual void ReleaseLogic(SpellProduct sp)
        {
            sp.caller.pool.Release(sp.gameObject, sp.GetComponent<PoolItem>().key);
        }
    }
}