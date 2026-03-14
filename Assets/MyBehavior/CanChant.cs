using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;


[TaskCategory("MyGame/NPC")]
public class CanChant : Conditional
{
    private NPCController _npc;
    public SharedTransform target;
    public SharedInt StoreChantMode;
    

    public override void OnAwake()
    {
        _npc = GetComponent<NPCController>();
    }

    public override TaskStatus OnUpdate()
    {
        if (_npc.anim.Dead || _npc.anim.Chant || _npc.anim.Jump)
            return TaskStatus.Failure;
        int result = _npc.NeedToChant(target.Value.GetComponent<CharController>());
        if (result > 0)
        {
            StoreChantMode.SetValue(result);
            return TaskStatus.Success;
        }
        else
        {
            StoreChantMode.SetValue(0);
            return TaskStatus.Failure;
        }
    }
}