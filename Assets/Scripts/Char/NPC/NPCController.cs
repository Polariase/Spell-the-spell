using JetBrains.Annotations;
using Player;
using SpellSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class SpellMemory
{
    public string spellFormula;
    public float score;

    public SpellMemory(string formula, float score)
    {
        spellFormula = formula;
        this.score = score;
    }
}

public class NPCController : CharController
{
    public NavMeshAgent agent;
    public NPCChantController chant;
    public Vector2 steerDir;
    public List<SpellMemory> aces;
    private List<SpellSegment> _segmentBuffer = new();
    private float _cachedAverageCost;
    public int maxMemorySize = 4;
    public float panicTimer;
    public float panicThreshold = 15f;
    public LayerMask targetLayerMask;
    public float difficulty = 1f;
    public bool isDefeatedToday = false;
    public float ExplorationRate => hp.fillAmount > 0.4f ? Mathf.Lerp(0f, 0.8f, hp.fillAmount) : 0.1f;

    public float SteerScale => 1f;
    public float DetectionRadius => 5f;
    public float Need2Dodge => 0.3f;//when the incoming projectile will hit within this time, start to dodge
    public float DodgeRadius => 1.5f;//when the projectiles are within this radius, decide if need to dodge

    public float retreatDistance = 0f;
    public float chaseDistance = 0f;

    public const float DAMAGE_SCORE = 2f;
    public const float PIERCE_SCORE = 1.5f;
    public const float USECOUNT_SCORE = 1.8f;
    public const float SPIN_SPEED_SCORE = 1f;
    public const float DISTANCE_SCORE = 1.5f;
    public const float SPEED_SCORE = 1.8f;
    public const float COOLDOWN_SCORE = -2f;
    public const float COST_SCORE = -3f;
    private float _baseDifficulty;

    public override bool CanLearnSegment(SpellSegment seg)
    {
        return seg.educable == 1;
    }

    public void Grow(int currentDay)
    {
        float difficultyScale = 1f + 0.1f * (currentDay - 1);
        if (difficultyScale < 1f)
            difficultyScale = 1f;
        difficulty = _baseDifficulty * difficultyScale;

        int dailyBaseExp = 200 + ((currentDay - 1) * 20);
        int totalExpGain = Mathf.RoundToInt(dailyBaseExp * 2 * difficulty);

        exp += totalExpGain;
        Debug.Log($"NPC {charName} (Diff: {difficulty:F2}) 成长! 获得经验: {totalExpGain}");
        int learnCount = 1;
        if (UnityEngine.Random.Range(1f, 2f) < difficulty)
            ++learnCount;
        if (UnityEngine.Random.Range(1f, 3f) < difficulty)
            ++learnCount;
        LearnNewSegments(learnCount);

        SpendExpToUpgrade();

        CalculateAverageCost();
    }

    private void LearnNewSegments(int count)
    {
        List<SpellSegment> unknownSegments = GetUnknownSegments();

        for (int i = 0; i < count; i++)
        {
            if (unknownSegments.Count == 0) break;

            int rndIndex = UnityEngine.Random.Range(0, unknownSegments.Count);
            SpellSegment toLearn = unknownSegments[rndIndex];

            LearnSegment(toLearn);

            unknownSegments.RemoveAt(rndIndex);
            Debug.Log($"NPC {charName} 新习得: {toLearn.segmentName}");
        }
    }

    private void SpendExpToUpgrade()
    {
        List<SpellSegment> candidates = GetAllKnownSegments();
        candidates.RemoveAll(seg => GetLevel(seg) >= seg.maxLevel || seg.educable == 0);
        while (exp > 0 && candidates.Count > 0)
        {
            for (int i = candidates.Count - 1; i >= 0; i--)
            {
                SpellSegment seg = candidates[i];
                int nextCost = seg.ExpCostAtLevel(GetLevel(seg) + 1);

                if (exp < nextCost)
                {
                    candidates.RemoveAt(i);
                }
            }

            if (candidates.Count == 0) break;

            int index = UnityEngine.Random.Range(0, candidates.Count);
            SpellSegment target = candidates[index];

            TryUpgradeSegment(target);

            if (GetLevel(target) >= target.maxLevel)
            {
                candidates.RemoveAt(index);
            }
        }
    }

    protected override void SetMoveDir()
    {
        if (!CanAct)
            return;
        Vector2 navDir = Vector2.zero;
        if (agent != null)
        {
            agent.nextPosition = transform.position;
            if (agent.remainingDistance > agent.stoppingDistance)
            {
                navDir = agent.desiredVelocity.normalized;
            }
        }
        if (steerDir != Vector2.zero)
        {
            moveDir = (navDir + steerDir * SteerScale).normalized;
        }
        else
            moveDir = navDir;
    }

    public bool Jump()
    {
        return PerformJump(moveDir);
    }

    protected override void OnDeathLogic()
    {
        base.OnDeathLogic();
        if (anim.Chant)
            chant.EndChant();
        TryGetComponent<BehaviorDesigner.Runtime.BehaviorTree>(out var behaviorTree);
        if (behaviorTree != null)
        {
            behaviorTree.DisableBehavior();
        }

        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }

    public override void Initialize(CharData data, bool maxLv = false)
    {
        base.Initialize(data, maxLv);
        _baseDifficulty = difficulty;
        CalculateAverageCost();
    }

    public void CompleteChant()
    {
        chant.StartChant(DecideSpell());
    }

    public void HastyChant()
    {
        chant.StartChant(InventQuickSpell());
    }


    protected override void OnUpdateLogic()
    {
        if (Keyboard.current.yKey.wasPressedThisFrame)
        {
            RefreshAces();
        }
        if (Keyboard.current.digit9Key.wasPressedThisFrame)
        {
            TakeDamage(new AttackData { damage = 50 });
        }
        if (!CanAct)
            return;
        if (ownedSpells.All(s => s == null))
        {
            if (panicTimer < panicThreshold)
                panicTimer += Time.deltaTime;
        }
        else
            panicTimer = 0f;
    }

    protected override void Awake()
    {
        base.Awake();
        agent = GetComponent<NavMeshAgent>();
        chant = GetComponent<NPCChantController>();
        aces = new();
        targetLayerMask = LayerMask.GetMask("Player", "Obstacle");

        if (agent != null)
        {
            agent.updateRotation = false;
            agent.updateUpAxis = false;
            agent.updatePosition = false;
            agent.autoBraking = false;
        }
    }

    public Spell GetBestAvailableSpell(Transform target, out Vector3 aimPos)
    {
        aimPos = Vector3.zero;
        Spell bestSpell = null;
        float bestScore = -1f;

        foreach (var spell in ownedSpells)
        {
            if (spell == null) continue;

            if (!spell.timer.IsReady || spell.useCount <= 0)
                continue;

            if (spell.predictor.PredictHit(spell, targetLayerMask, target, out Vector3 calculatedDest))
            {
                if (spell.damage > bestScore)
                {
                    bestScore = spell.damage;
                    bestSpell = spell;
                    aimPos = calculatedDest;
                }
            }
        }
        return bestSpell;
    }

    public void PerformAttack(Spell spell, Vector3 targetPos)
    {
        if (anim.Dead || anim.Jump || anim.Chant)
            return;
        anim.SetAttack();

        spell.Cast(targetPos, out bool isDepleted);

        if (isDepleted)
        {
            DisposeSpell(spell);
        }
    }

    public void AutoEquipSpell(Spell newSpell)
    {
        if (newSpell == null) return;

        for (int i = 0; i < ownedSpells.Length; i++)
        {
            if (ownedSpells[i] == null)
            {
                ownedSpells[i] = newSpell;
                Debug.Log($"装备新法术 '{newSpell.spellName}' 到槽位 {i} (空位)");
                return;
            }
        }

        int minUseIndex = -1;
        int minUseCount = int.MaxValue;

        for (int i = 0; i < ownedSpells.Length; i++)
        {
            if (ownedSpells[i].useCount < minUseCount)
            {
                minUseCount = ownedSpells[i].useCount;
                minUseIndex = i;
            }
        }

        if (minUseIndex != -1)
        {
            Debug.Log($"替换法术 '{ownedSpells[minUseIndex].spellName}' (剩余 {minUseCount} 次) 为 '{newSpell.spellName}'");
            ownedSpells[minUseIndex] = newSpell;
        }
    }

    public enum MotionMode
    {
        Chase,
        Retreat,
        Tactic
    }

    public MotionMode GetMotion(CharController target)
    {
        float attackDistance = GetMaxEffectiveDistance();
        float dangerDistance = GetDangerDistance(target);
        if (attackDistance == 0)
            retreatDistance = MathF.Max(dangerDistance * 0.7f, 4f);
        else
            retreatDistance = Mathf.Max(Mathf.Min(attackDistance * 0.5f, dangerDistance), 2f);
        chaseDistance = Mathf.Max(attackDistance, retreatDistance + 4f);
        if(target == null)
        {
            return MotionMode.Tactic;
        }
        Vector3 targetPos = target.transform.position;
        float dist = (targetPos - transform.position).magnitude;
        if (dist < retreatDistance)
        {
            return MotionMode.Retreat;
        }
        else if (dist < chaseDistance)
        {
            return MotionMode.Tactic;
        }
        else
        {
            return MotionMode.Chase;
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        // 只有在运行时才画动态圈，否则没数据
        if (!Application.isPlaying) return;

        // 但你的逻辑是基于“与 Target 的距离”，所以圆心应该是 Target
        // 为了方便调试，我们尝试找一下 Target
        var player = PlayerController.Instance; // 仅调试用，性能无所谓
        if (player != null)
        {
            Vector3 center = player.transform.position;

            // 1. 绘制 Retreat 区域 (红色 - 危险区)
            Gizmos.color = new Color(1f, 0f, 0f, 0.3f); // 半透明红
            Gizmos.DrawSphere(center, retreatDistance);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(center, retreatDistance);

            // 2. 绘制 Tactic 区域 (绿色 - 黄金输出区)
            // Tactic 是一个环形，我们在 Chase 距离画个外圈
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(center, chaseDistance);

            // 在 NPC 头顶显示当前状态文字 (需要 Scene 窗口开启 Gizmos)
            UnityEditor.Handles.Label(transform.position + Vector3.up * 2,
                $"Mode: {GetMotion(player)}\nRetreat: {retreatDistance:F1}\nChase: {chaseDistance:F1}");
        }
    }
#endif

    public float GetMaxEffectiveDistance()
    {
        float maxDistance = 0f;
        foreach (Spell item in ownedSpells)
        {
            if (item == null)
                continue;
            maxDistance = Mathf.Max(maxDistance, item.distance * item.predictor.EffectiveDistanceScale);
        }
        return maxDistance;
    }

    public float GetDangerDistance(CharController danger)
    {
        if (danger == null)
            return 0f;
        float dangerDistance = 0f;
        foreach (Spell item in danger.ownedSpells)
        {
            if (item == null)
                continue;
            dangerDistance = Mathf.Max(dangerDistance, item.speed * 0.5f);
        }
        return dangerDistance;
    }

    public float GetIdealDistance()
    {
        return (chaseDistance + retreatDistance) / 2f;
    }

    public bool HasBunker(CharController target)
    {
        if (target == null) return false;

        Vector3 startPos = transform.position;
        Vector3 endPos = target.transform.position;

        RaycastHit2D hit = Physics2D.Linecast(startPos, endPos, LayerMask.GetMask("Obstacle"));

        if (hit.collider != null)
        {
            return true;
        }

        return false;
    }

    public int NeedToChant(CharController target)
    {
        if (anim.Chant || anim.Dead || anim.Jump)
            return 0;
        int spellCount = 0;
        foreach (var spell in ownedSpells)
        {
            if (spell != null && spell.useCount > 0)
                ++spellCount;
        }
        bool hasBunker = HasBunker(target);
        float mpRatio = MP / _cachedAverageCost;
        MotionMode currentMode = GetMotion(target);
        bool isSafe = currentMode == MotionMode.Chase || (currentMode != MotionMode.Retreat && hasBunker);
        bool isAcceptable = currentMode != MotionMode.Retreat || hasBunker;
        if (mpRatio >= 1.2f && spellCount < 4 && isSafe)
            return 2;//save for rainy days
        if (spellCount == 0 && mpRatio >= 1f && isSafe)
            return 2;//is safe but has no spell
        if (spellCount == 0 && mpRatio >= 0.5f && isAcceptable)
            return 1;//quick chant
        if (panicTimer >= panicThreshold && spellCount == 0 && mpRatio >= 0.3f)
            return 1;//panic chant
        return 0;
    }

    public void CalculateAverageCost()
    {
        float avgArcana = CalculateSegmentTypeAverage(knownArcana);
        float avgTrail = CalculateSegmentTypeAverage(knownTrail);
        float avgModifier = CalculateSegmentTypeAverage(knownModifier);
        float avgElement = CalculateSegmentTypeAverage(knownElement);

        _cachedAverageCost = avgArcana + avgTrail + avgModifier + avgElement;

        _cachedAverageCost *= 1.1f;

        Debug.Log($"NPC {name} 更新了平均法术消耗: {_cachedAverageCost}");
    }

    private float CalculateSegmentTypeAverage<T>(Dictionary<T, int> dict) where T : SpellSegment
    {
        if (dict == null || dict.Count == 0) return 0f;

        long totalCost = 0;
        foreach (var kvp in dict)
        {
            T segment = kvp.Key;
            int level = kvp.Value;

            totalCost += segment.GetCost(level);
        }

        return (float)totalCost / dict.Count;
    }

    public string DecideSpell()
    {
        bool shouldExplore = (aces.Count == 0) || (UnityEngine.Random.value < ExplorationRate);
        Debug.Log("explore rate:" + ExplorationRate);
        if (shouldExplore)
        {
            Debug.Log("NPC Explored:");
            return InventNewSpell();
        }
        else
        {
            return PickAces();
        }
    }

    private string PickAces()
    {
        if (aces.Count == 0) return "";
        return aces[UnityEngine.Random.Range(0, aces.Count)].spellFormula;
    }

    private string InventNewSpell()
    {
        _segmentBuffer.Clear();
        _segmentBuffer.Add(RandomSegment(knownArcana));
        _segmentBuffer.Add(PickBestElement());
        _segmentBuffer.Add(RandomSegment(knownTrail));
        _segmentBuffer.Add(RandomSegment(knownModifier));
        _segmentBuffer.Sort(SortSegmentsByPriority);

        var validIds = _segmentBuffer.Where(s => s != null).Select(s => s.id);
        string formula = string.Join(" ", validIds);

        EvaluateAndMemorize(formula);
        return formula;
    }

    private string InventQuickSpell()
    {
        _segmentBuffer.Clear();
        _segmentBuffer.Add(RandomSegment(knownArcana));
        _segmentBuffer.Add(PickBestElement());

        var validIds = _segmentBuffer.Where(s => s != null).Select(s => s.id);
        return string.Join(" ", validIds);
    }

    private static int SortSegmentsByPriority(SpellSegment a, SpellSegment b)
    {
        if (a == null && b == null) return 0;
        if (a == null) return 1;
        if (b == null) return -1;

        bool isModA = a is ISpellModifier;
        bool isModB = b is ISpellModifier;

        if (!isModA && isModB) return -1;
        if (isModA && !isModB) return 1;

        if (isModA && isModB)
        {
            var modA = a as ISpellModifier;
            var modB = b as ISpellModifier;
            return modA.DefaultPriority.CompareTo(modB.DefaultPriority);
        }

        return a.segmentType.CompareTo(b.segmentType);
    }

    private SpellSegment PickBestElement()
    {
        if (knownElement.Count == 0)
            return null;
        Element bestElement = knownElement.Keys.ElementAt(0);
        float maxScale = -1f;

        foreach (Element seg in knownElement.Keys)
        {
            if (seg == null) continue;

            float scale = seg.elementScale * ElementManager.TypeScale(seg.elementType, PlayerController.Instance.majorType) * (seg.elementType == majorType ? 1.1f : 1f);
            if (scale > maxScale)
            {
                maxScale = scale;
                bestElement = seg;
            }
        }
        return bestElement;
    }

    public void ResetBattleState()
    {
        hp.FullRecovery();
        mp.FullRecovery();
        sp.FullRecovery();
        if (anim.Chant)
        {
            chant.Interrupt();
        }
        anim.SetDead(false);
        anim.SetMove(false);
        anim.SetChant(false);
        anim.SetJump(false);
        race.Reset();
        ResetLayerAndPhysics();

        TryGetComponent<BehaviorDesigner.Runtime.BehaviorTree>(out var behaviorTree);
        if (behaviorTree != null)
        {
            behaviorTree.EnableBehavior();
        }

        if (agent != null)
        {
            agent.isStopped = false;
            agent.ResetPath();
            agent.velocity = Vector3.zero;
        }

        panicTimer = 0f;
        steerDir = Vector2.zero;
    }

    public void RefreshAces()
    {
        foreach (var ace in new List<SpellMemory>(aces))
            EvaluateAndMemorize(ace.spellFormula);
    }

    public void EvaluateAndMemorize(string formula)
    {
        List<SpellSegment> segments = new();
        foreach (var word in formula.Split(' ')) segments.Add(SpellParser.ParseSegment(word));

        Spell spell = SpellParser.TryCompose(this, segments);
        if (spell == null) return;

        Arcana arcana = segments.Find(s => s is Arcana) as Arcana;

        float score = EvaluateSpell(spell, arcana);

        TryMemorize(new SpellMemory(formula, score));
    }

    public float EvaluateSpell(Spell spell, Arcana weight)
    {
        float score = 0f;

        score += spell.damage / Arcana.BaseDamage * DAMAGE_SCORE;

        score += spell.distance / Arcana.BaseDistance * weight.distanceWeight * DISTANCE_SCORE;

        score += spell.speed / Arcana.BaseSpeed * weight.speedWeight * SPEED_SCORE;

        score += spell.spinSpeed / Arcana.BaseSpinSpeed * weight.spinSpeedWeight * SPIN_SPEED_SCORE;

        score += spell.cooldown / Arcana.BaseCooldown * COOLDOWN_SCORE;

        score += spell.pierce / Arcana.BasePierce * PIERCE_SCORE;

        score += spell.segmentCount * 1f;

        score += spell.mpCost / mp.Max * COST_SCORE;

        return score;
    }

    public void TryMemorize(SpellMemory newMemory)
    {
        SpellMemory existing = aces.Find(m => m.spellFormula == newMemory.spellFormula);
        if (existing != null)
        {
            Debug.Log("update score,old score" + existing.score + " new score:" + newMemory.score);
            existing.score = newMemory.score;
            aces.Sort((a, b) => b.score.CompareTo(a.score));
            return;
        }

        if (aces.Count == maxMemorySize && newMemory.score < aces[^1].score)
            return;

        aces.Add(newMemory);

        aces.Sort((a, b) => b.score.CompareTo(a.score));

        if (aces.Count > maxMemorySize)
        {
            int excessCount = aces.Count - maxMemorySize;

            for (int i = maxMemorySize; i < aces.Count; i++)
            {
                Debug.Log($"移除多余法术: {aces[i].spellFormula} (分: {aces[i].score})");
            }

            aces.RemoveRange(maxMemorySize, excessCount);
        }
    }

    public override HitResult TakeDamage(in AttackData data)
    {
        chant.OnTakeDamage();
        return base.TakeDamage(data);
    }
}