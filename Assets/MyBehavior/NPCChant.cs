using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using SpellSystem;

[TaskCategory("MyGame/NPC")]
[TaskDescription("¿ªÊ¼Ò÷³ª")]
public class NPCChant : Action
{
    private NPCController _npc;
    public SharedInt chantMode;

    public override void OnAwake()
    {
        _npc = GetComponent<NPCController>();
    }

    public override TaskStatus OnUpdate()
    {
        if(chantMode.Value<=0)
            return TaskStatus.Failure;
        else if(chantMode.Value==1)
        {
            _npc.HastyChant();
        }
        else if(chantMode.Value ==2)
        {
            _npc.CompleteChant();
        }
        return TaskStatus.Success;
    }
}
