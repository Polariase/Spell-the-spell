using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

[TaskCategory("MyGame/NPC")]
public class CanSeePlayer2D : Conditional
{
    public float viewRadius = 30f;
    public LayerMask targetLayer;
    public SharedTransform storeTarget;

    public SharedVector3 storeLastPosition;
#if UNITY_EDITOR
    public override void OnDrawGizmos()
    {
        if (Owner == null) return;
        UnityEditor.Handles.color = new Color(1, 1, 0, 0.3f);
        UnityEditor.Handles.DrawWireDisc(Owner.transform.position, Vector3.forward, viewRadius);
    }
#endif
    public override TaskStatus OnUpdate()
    {
        if (transform == null) return TaskStatus.Failure;

        Collider2D hit = Physics2D.OverlapCircle(transform.position, viewRadius, targetLayer);

        if (hit != null)
        {
            storeTarget.Value = hit.transform;
            storeLastPosition.Value = hit.transform.position;
            return TaskStatus.Success;
        }
        return TaskStatus.Failure;
    }
}