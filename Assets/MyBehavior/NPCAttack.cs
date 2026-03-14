using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using SpellSystem;

[TaskCategory("MyGame/NPC")]
[TaskDescription("¹¥»÷Ä¿±ê")]
public class NPCAttack : Action
{
    private NPCController _npc;
    public SharedSpell aimingSpell;
    public SharedVector3 aimPos;


    public override void OnAwake()
    {
        _npc = GetComponent<NPCController>();
    }

    public override TaskStatus OnUpdate()
    {
        Spell spell = aimingSpell.Value;
        if (spell == null || aimPos.Value == Vector3.zero || _npc.anim.Dead || _npc.anim.Chant || _npc.anim.Jump)
            return TaskStatus.Failure;
        _npc.PerformAttack(spell, aimPos.Value);
        return TaskStatus.Success;
    }
}
