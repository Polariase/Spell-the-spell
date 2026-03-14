using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine.AI;
using System.Net.Http.Headers;
using UnityEngine.InputSystem.XR;
using TMPro;
using UnityEngine.Rendering.Universal;
using System.Runtime.CompilerServices;

[TaskCategory("MyGame/NPC")]
[TaskDescription(" 战术移动节点")]
public class NPCTacticalMove : Action
{
    public SharedTransform target;

    private NPCController _npc;
    private NavMeshAgent _agent;
    private float _updateTimer;
    private float _veerTimer;
    private float _noiseOffset;
    private float _noiseTimer;
    public bool clockWise = true;
    public float veerRate = 2f;
    public float idealDistance = 0f;
    public float updateRate = 0.2f;
    public float driftMagnitude = 0f;
    public float driftSpeed = 0.5f;
    public float springStrength = 0.9f; //[0.1f,1f]
    public float forwardRiskPenalty = 0.5f;//[0f,1f]
    public float MoveAmount => _npc.Speed * updateRate;

    private const float surplusScale = 1.2f;


    public override void OnAwake()
    {
        _npc = GetComponent<NPCController>();
        _agent = GetComponent<NavMeshAgent>();
    }

    public override void OnStart()
    {
        _updateTimer = 0;
        _veerTimer = 0;
        _noiseOffset = Random.Range(0f, 100f);
        _noiseTimer = Random.Range(0f, 100f);
    }

    public override TaskStatus OnUpdate()
    {
        if (target.Value == null || _npc == null) return TaskStatus.Failure;

        if (!_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance + 0.1f)
        {
            _updateTimer = updateRate;
            _veerTimer = veerRate;
        }

        NPCController.MotionMode currentMode = _npc.GetMotion(target.Value.GetComponent<CharController>());
        idealDistance = _npc.GetIdealDistance();
        driftMagnitude = idealDistance - _npc.retreatDistance;

        _updateTimer += Time.deltaTime;
        if (_updateTimer < updateRate) return TaskStatus.Running;
        _updateTimer = 0;


        HandleTacticalDrift(currentMode);

        Vector3 finalDest = Vector3.zero;
        bool needSample = true;

        switch (currentMode)
        {
            case NPCController.MotionMode.Chase:
                finalDest = target.Value.position;
                needSample = false;
                break;

            case NPCController.MotionMode.Retreat:
                finalDest = CalculateRetreatPosition();
                needSample = false;
                break;
            case NPCController.MotionMode.Tactic:
                finalDest = CalculateTacticalPosition();
                needSample = true;
                break;
        }

        if (needSample)
        {
            if (NavMesh.SamplePosition(finalDest, out NavMeshHit hit, _npc.Speed * updateRate * surplusScale, NavMesh.AllAreas))
            {
                _agent.SetDestination(hit.position);
            }
            else
            {
                _agent.ResetPath();
            }
        }
        else
        {
            _agent.SetDestination(finalDest);
        }

        return TaskStatus.Running;
    }

    private void HandleTacticalDrift(NPCController.MotionMode currentMode)
    {
        if (currentMode == NPCController.MotionMode.Tactic)
        {
            _noiseTimer += updateRate * driftSpeed;
            if (_noiseTimer > 10000f) _noiseTimer -= 10000f;

            _veerTimer += updateRate;
            if (_veerTimer > veerRate)
            {
                if (Random.Range(0f, 1f) < 0.2f)
                {
                    clockWise = !clockWise;
                    _veerTimer = Random.Range(0f, 1f);
                }
            }
        }
        else
        {
            _veerTimer = 0;
        }
    }

    private Vector3 CalculateRetreatPosition()
    {
        Vector3 targetPos = target.Value.position;
        Vector3 myPos = transform.position;
        Vector3 dirToTarget = (targetPos - myPos).normalized;

        int steps = 8;
        float bestScore = -Mathf.Infinity;
        Vector3 bestDir = -dirToTarget;

        for (int i = 0; i < steps; i++)
        {
            float angle = i * (360f / steps);
            Quaternion rotation = Quaternion.Euler(0, 0, angle);
            Vector3 checkDir = rotation * -dirToTarget;

            float score = 0;

            bool blockedByWall = NavMesh.Raycast(myPos, myPos + MoveAmount * surplusScale * checkDir, out NavMeshHit navHit, NavMesh.AllAreas);

            RaycastHit2D playerHit = Physics2D.Raycast(myPos, checkDir, MoveAmount * surplusScale, LayerMask.GetMask("Player"));
            bool blockedByPlayer = playerHit.collider != null;

            if (blockedByWall || blockedByPlayer)
            {
                score -= 1000f;

                if (blockedByWall)
                {
                    score += navHit.distance;
                }
                else if (blockedByPlayer)
                {
                    score += playerHit.distance;
                }
            }
            else
            {
                score += 1000f;
            }

            float dot = Vector3.Dot(checkDir, dirToTarget);

            if (dot < 0)
            {
                score += Mathf.Abs(dot) * 200f;
            }
            else
            {
                score -= dot * 200f * forwardRiskPenalty;
            }

            if (score > bestScore)
            {
                bestScore = score;
                bestDir = checkDir;
            }
        }

        return myPos + bestDir * (MoveAmount * surplusScale);
    }

    private Vector3 CalculateTacticalPosition()
    {
        Vector3 targetPos = target.Value.position;
        Vector3 myPos = transform.position;
        Vector3 toTarget = targetPos - myPos;
        Vector3 dirToTarget = toTarget.normalized;
        float currentDist = toTarget.magnitude;

        Vector3 tangent = new Vector3(-dirToTarget.y, dirToTarget.x, 0) * driftMagnitude;
        if (!clockWise) tangent = -tangent;

        float noise01 = Mathf.PerlinNoise(_noiseTimer, _noiseOffset);
        float noiseMinus1To1 = (noise01 * 2.0f) - 1.0f;
        float currentIdealDist = idealDistance + (noiseMinus1To1 * driftMagnitude);
        float rawError = currentDist - currentIdealDist;
        Vector3 correction = rawError * springStrength * dirToTarget;
        Vector3 finalDir = (tangent + correction).normalized;

        return myPos + MoveAmount * surplusScale * finalDir;
    }
}