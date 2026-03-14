using System;
using System.Collections;
using System.Collections.Generic;
using System.Transactions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

namespace SpellSystem
{
    public class SpellProduct : MonoBehaviour, IHittable
    {
        private static int LAYER_PLAYER;
        private static int LAYER_NPC;
        private static int LAYER_PLAYER_PROJ;
        private static int LAYER_NPC_PROJ;

        public enum EndMode
        {
            Alive,
            Expire,
            Hit,
            Crash
        }
        public EndMode end;

        public SpellRuntimeContext ctx;
        public float distance;
        public Spell caller;
        public Vector3 moveDir;
        public bool ready = false;
        public Rigidbody2D rb;
        public SpriteRenderer sr;
        public float lifetime;
        public Vector2 dest;
        public float speed;
        public bool spinning;
        public float spinSpeed;
        public int pierce;
        public ElementType elementType;
        public Vector3 virtualDir;
        public Vector3 virtualPos;
        public Vector3 offset;
        public Action<SpellProduct> BaseMoveLogic;
        public Action<SpellProduct> ExtraMoveLogic;
        public Func<SpellProduct, bool> ExpireLogic;
        public Action<IHittable, SpellProduct> AttackLogic;

        //debug
        public bool showDebugGizmos = true;
        public float gizmoLineLength = 2.0f;

        private void OnDrawGizmos()
        {
            if (!showDebugGizmos || !Application.isPlaying) return;
            Gizmos.color = Color.blue;
            Vector3 vDirEnd = transform.position + virtualDir * gizmoLineLength;
            Gizmos.DrawLine(transform.position, vDirEnd);
            Gizmos.DrawLine(vDirEnd, vDirEnd - virtualDir * 0.2f + Vector3.up * 0.1f);
            Gizmos.DrawLine(vDirEnd, vDirEnd - virtualDir * 0.2f - Vector3.up * 0.1f);
            Gizmos.color = Color.red;
            Vector3 mDirEnd = transform.position + moveDir * gizmoLineLength;
            Gizmos.DrawLine(transform.position, mDirEnd);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(virtualPos, 0.2f);
            Gizmos.color = new Color(1, 0.92f, 0.016f, 0.5f);
            Gizmos.DrawLine(transform.position, virtualPos);
        }
        //debug

        public void Init(Spell spell, Vector3 destination)
        {
            caller = spell;
            int casterLayer = caller.caster.gameObject.layer;
            if (casterLayer == LAYER_PLAYER)
                gameObject.layer = LAYER_PLAYER_PROJ;
            else if (casterLayer == LAYER_NPC)
                gameObject.layer = LAYER_NPC_PROJ;

            end = EndMode.Alive;
            elementType = caller.elementType;
            sr.color = ElementManager.GetColor(elementType);
            dest = destination;
            caller.SetParam?.Invoke(this);
            BaseMoveLogic = caller.BaseMoveLogic;
            ExtraMoveLogic = caller.ExtraMoveLogic;
            ExpireLogic = caller.ExpireLogic;
            AttackLogic = caller.AttackLogic;
            moveDir = virtualDir = (dest - (Vector2)caller.caster.transform.position).normalized;
            transform.position = virtualPos = caller.caster.transform.position + 0.5f * virtualDir;
            offset = Vector3.zero;
            speed = caller.speed;
            pierce = caller.pierce;
            distance = caller.distance;
            spinning = caller.spinning;
            caller.SetParam?.Invoke(this);
            if (spinning)
                spinSpeed = caller.spinSpeed;
            else
                spinSpeed = 0f;
            HandleSpin();
            ready = true;
            lifetime = 0f;
        }

        public void Free()
        {
            ready = false;
            caller.ReleaseLogic.Invoke(this);
        }

        private void Move()
        {
            BaseMoveLogic?.Invoke(this);
            ExtraMoveLogic?.Invoke(this);
            Vector3 toMove = virtualPos + offset;
            Vector3 deltaMove = toMove - transform.position;
            rb.MovePosition(toMove);
            moveDir = deltaMove.normalized;
            distance -= deltaMove.magnitude;
            offset = Vector3.zero;
            if (ExpireLogic.Invoke(this))
            {
                end = EndMode.Expire;
                Free();
                return;
            }
        }

        public void HandleSpin()
        {
            if (spinning)
            {
                transform.Rotate(0, 0, spinSpeed * Time.fixedDeltaTime);
            }
            else
            {
                if (moveDir != Vector3.zero)
                {
                    float angle = Mathf.Atan2(moveDir.y, moveDir.x) * Mathf.Rad2Deg;
                    angle -= 45f;
                    transform.rotation = Quaternion.Euler(0f, 0f, angle);
                }
            }
        }

        protected void Awake()
        {
            ctx = new();
            rb = gameObject.GetComponent<Rigidbody2D>();
            sr = gameObject.GetComponent<SpriteRenderer>();
            LAYER_PLAYER = LayerMask.NameToLayer("Player");
            LAYER_NPC = LayerMask.NameToLayer("NPC");
            LAYER_PLAYER_PROJ = LayerMask.NameToLayer("PlayerProjectile");
            LAYER_NPC_PROJ = LayerMask.NameToLayer("NPCProjectile");
        }

        protected void FixedUpdate()
        {
            if (!ready)
                return;
            lifetime += Time.fixedDeltaTime;
            Move();
            HandleSpin();
        }

        public void OnTriggerEnter2D(Collider2D other)
        {
            if (!ready)
                return;
            if (other.TryGetComponent(out SpellProduct otherSpell))
            {
                if (gameObject.layer == LAYER_PLAYER_PROJ && otherSpell.gameObject.layer == LAYER_NPC_PROJ)
                {
                    ResolveCrash(this, otherSpell);
                }
                return;
            }
            if (other.TryGetComponent(out IHittable target))
            {
                AttackLogic(target, this);
            }
        }

        private void ResolveCrash(SpellProduct sp1, SpellProduct sp2)
        {
            int dmg1 = GetCrashPower(sp1, sp2);
            int dmg2 = GetCrashPower(sp2, sp1);

            if (dmg1 <= 0) dmg1 = 1;
            if (dmg2 <= 0) dmg2 = 1;

            if (dmg1 >= dmg2)
            {
                sp1.AttackLogic(sp2, sp1);
            }
            else
            {
                sp2.AttackLogic(sp1, sp2);
            }
        }

        private int GetCrashPower(SpellProduct attacker, SpellProduct target)
        {
            int rawDmg = SegmentMap.Get(attacker.caller.arcanaId) is Arcana segment ? segment.BuildAttackData(target, attacker).damage : 1;
            return ElementManager.TypeScale(rawDmg, attacker.elementType, target.elementType);
        }


        public HitResult TakeDamage(in AttackData data)
        {
            int scaledDamage = ElementManager.TypeScale(data.damage, data.elementType, elementType);
            AttackData counterData = ((Arcana)SegmentMap.Get(caller.arcanaId)).BuildAttackData(data.attacker.GetComponent<SpellProduct>(), this);
            int counterDamage = ElementManager.TypeScale(counterData.damage, elementType, data.elementType);
            if (counterDamage <= 0) counterDamage = 1;
            float times = (float)scaledDamage / counterDamage;
            if (times <= 0) times = 0.1f;
            int hitLost = UnityEngine.Random.value < (1f / times) ? 1 : 0;
            int counterLost = times > 1f ? 1 + (int)((times - 1f) / 0.5f) : 1;
            bool crashed = false;
            pierce -= counterLost;
            if (pierce < 0)
            {
                Debug.Log(this.name + " crashed by " + data.attacker.name + "\nattacker damage:" + scaledDamage + " counter damage:" + counterDamage);
                crashed = true;
                end = EndMode.Crash;
                PopupManager.Instance.CreateCrashPopup(transform.position);
                Free();
            }
            return new HitResult
            {
                damageDealt = 0,
                target = this,
                targetDied = crashed,
                hitCost = hitLost
            };
        }
    }
}


