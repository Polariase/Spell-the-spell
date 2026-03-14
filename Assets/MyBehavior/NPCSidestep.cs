using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;
using SpellSystem;

[TaskCategory("MyGame/NPC")]
[TaskDescription("计算子弹斥力并施加给 NPC，不直接控制移动")]
public class NPCSidestep : Action
{
    public LayerMask projectileLayer;
    private NPCController _npc;

    private float _timer;
    private float Interval => 0.2f / _npc.difficulty;

    public override void OnAwake()
    {
        _npc = GetComponent<NPCController>();
        projectileLayer = 1 << LayerMask.NameToLayer("PlayerProjectile");
    }

    public override void OnStart()
    {
        _npc.steerDir = Vector2.zero;
    }

    public override TaskStatus OnUpdate()
    {
        if(_timer < Interval)
        {
            _timer += Time.deltaTime;
            return TaskStatus.Running;
        }

        _timer = 0f;

        Vector2 myPos = transform.position;
        Vector2 repulsionForce = Vector2.zero;

        Collider2D[] threats = Physics2D.OverlapCircleAll(myPos, _npc.DetectionRadius, projectileLayer);

        foreach (var threat in threats)
        {
            Vector2 bulletPos = threat.transform.position;
            Vector2 toMe = myPos - bulletPos;
            float dist = toMe.magnitude;
            toMe = toMe.normalized;
            Vector2 bulletDir = threat.GetComponent<SpellProduct>().moveDir;
            float dot = Vector2.Dot(bulletDir, toMe);
            float forceStrength = 3f * _npc.DetectionRadius / (dist + _npc.DetectionRadius);

            if (dot > 0.7f)
            {
                Vector2 rightTangent = new(-bulletDir.y, bulletDir.x);
                Vector2 dodgeDir = Vector2.Dot(rightTangent, toMe) > 0 ? rightTangent : -rightTangent;
                repulsionForce += forceStrength * 2f * dodgeDir;
            }
            else if (dot > 0f)
            {
                repulsionForce += forceStrength * 0.5f * toMe;
            }
            else
            {
                repulsionForce += forceStrength * 0.1f * toMe;
            }
        }
        _npc.steerDir = repulsionForce;
        return TaskStatus.Running;
    }

    public override void OnEnd()
    {
        if (_npc != null)
        {
            _npc.steerDir = Vector2.zero;
        }
    }
}
