using BehaviorDesigner.Runtime.Tasks;
using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[TaskCategory("MyGame/NPC")]
[TaskDescription("NPC π”√Ã¯‘æ∂„±‹Õ˛–≤")]
public class NPCDodge : Action
{
    private NPCController _npc;
    public float dangerThreshold;
    public LayerMask projectileLayer;

    public override void OnAwake()
    {
        _npc = GetComponent<NPCController>();
        dangerThreshold = _npc.Need2Dodge;
        projectileLayer = 1 << LayerMask.NameToLayer("PlayerProjectile");
    }

    public override TaskStatus OnUpdate()
    {
        if (_npc.anim.Jump || _npc.anim.Chant || _npc.anim.Dead)
            return TaskStatus.Running;
        Collider2D[] threats = Physics2D.OverlapCircleAll(transform.position, _npc.DodgeRadius, projectileLayer);
        Vector2 myPos = transform.position;
        foreach (var threat in threats)
        {
            Vector2 bulletPos = threat.transform.position;
            Vector2 toMe = myPos - bulletPos;
            float dist = toMe.magnitude;
            toMe = toMe.normalized;
            SpellProduct bullet = threat.GetComponent<SpellProduct>();
            float dot = Vector2.Dot(bullet.moveDir, toMe);
            if (dot > 0.8f && dist / bullet.speed <= _npc.Need2Dodge)
            {
                if (_npc.Jump())
                    return TaskStatus.Success;
                else
                    return TaskStatus.Running;
            }
        }
        return TaskStatus.Running;
    }


}
