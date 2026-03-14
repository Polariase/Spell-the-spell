using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using SpellSystem;
using UnityEngine.Rendering.Universal;

[TaskCategory("MyGame/NPC")]
[TaskDescription("判断是否能攻击到玩家")]
public class CanAttack : Conditional
{
    private NPCController _npc;
    public SharedTransform target;

    public SharedSpell outSpell;
    public SharedVector3 outAimPos;

    private float _timer;
    private float Interval => 0.2f / _npc.difficulty;

    public override void OnAwake()
    {
        _npc = GetComponent<NPCController>();
    }

    public override TaskStatus OnUpdate()
    {
        if (_timer < Interval)
        {
            _timer += Time.deltaTime;
            return TaskStatus.Failure;
        }
        if (target.Value == null || _npc.anim.Jump || _npc.anim.Chant || _npc.anim.Dead) return TaskStatus.Failure;
        target.Value.TryGetComponent(out CharController ctrl);
        if (ctrl == null || ctrl.isInvulnerable)
        {
            return TaskStatus.Failure;
        }

            Spell best = _npc.GetBestAvailableSpell(target.Value, out Vector3 aimPos);
        if (best != null)
        {
            outSpell.Value = best;
            outAimPos.Value = aimPos;
            _timer = 0f;
            return TaskStatus.Success;
        }
        return TaskStatus.Failure;
    }
}
