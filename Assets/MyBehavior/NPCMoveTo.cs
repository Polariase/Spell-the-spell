using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

[TaskCategory("MyGame/NPC")]
[TaskDescription("移动到具体的坐标点")]
public class NPCMoveTo : Action
{
    public SharedVector3 targetPosition;
    public float stopDistance = 0.5f;

    private NPCController _npc;

    public override void OnAwake()
    {
        _npc = GetComponent<NPCController>();
    }

    public override void OnStart()
    {
        _npc.agent.SetDestination(targetPosition.Value);
    }

    public override TaskStatus OnUpdate()
    {
        if (!_npc.agent.hasPath && !_npc.agent.pathPending)
        {
            _npc.agent.SetDestination(targetPosition.Value);
        }

        if (!_npc.agent.pathPending && _npc.agent.remainingDistance <= _npc.agent.stoppingDistance + 0.1f)
        {
            _npc.agent.ResetPath();
            return TaskStatus.Success;
        }

        return TaskStatus.Running;
    }
}