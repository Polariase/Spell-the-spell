using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLayerMask
{
    [TaskCategory("Unity/LayerMask")]
    [TaskDescription("Gets the originalLayer of a GameObject.")]
    public class GetLayer : Action
    {
        [Tooltip("The GameObject to set the originalLayer of")]
        public SharedGameObject targetGameObject;
        [Tooltip("The name of the originalLayer to get")]
        [RequiredField]
        public SharedString storeResult;

        public override TaskStatus OnUpdate()
        {
            var currentGameObject = GetDefaultGameObject(targetGameObject.Value);
            storeResult.Value = LayerMask.LayerToName(currentGameObject.layer);
            return TaskStatus.Success;
        }

        public override void OnReset()
        {
            targetGameObject = null;
            storeResult = "";
        }
    }
}