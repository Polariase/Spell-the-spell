using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[TaskCategory("MyGame/NPC")]
public class CanAct : Conditional
{
    private NPCController _npc;

    public override void OnAwake()
    {
        _npc = GetComponent<NPCController>();
    }

    public override TaskStatus OnUpdate()
    {
        if (!_npc.isDummy)
            return TaskStatus.Success;
        else
            return TaskStatus.Failure;
    }
}
