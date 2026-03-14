using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

[TaskCategory("MyGame/NPC")]
[TaskDescription("Í£Ö¹ NPC ÒÆ¶¯")]
public class NPCStop : Action
{
    private NPCController _npcController;

    public override void OnAwake()
    {
        _npcController = GetComponent<NPCController>();
    }

    public override TaskStatus OnUpdate()
    {
        if (_npcController == null) return TaskStatus.Failure;
        _npcController.moveDir = Vector2.zero;
        return TaskStatus.Success;
    }
}