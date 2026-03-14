using UnityEngine;
using Player;
using SpellSystem;
using System.Collections;

public class CombatManager : MonoBehaviour
{
    public static CombatManager Instance { get; private set; }

    [Header("运行时引用")]
    public PlayerController player;
    public NPCController enemy;

    private bool _isExamMode = false;
    private float _examTimer = 0f;
    private const float EXAM_TIME_LIMIT = 240f;

    private bool _isBattleActive = false;

    private void Awake()
    {
        if(Instance!=null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        if (_isBattleActive && _isExamMode)
        {
            _examTimer += Time.deltaTime;

            if (_examTimer >= EXAM_TIME_LIMIT)
            {
                EndBattle(true); // 时间到算存活，传入 true
            }
        }
    }

    public void SetupBattle(PlayerController p, NPCController e, bool isExam = false)
    {
        player = p;
        enemy = e;
        _isBattleActive = true;
        _isExamMode = isExam;
        _examTimer = 0f;

        player.OnDead += OnPlayerDead;
        enemy.OnDead += OnEnemyDead;
        Debug.Log("战斗开始！");
    }

    private void OnPlayerDead(CharController victim)
    {
        if (!_isBattleActive) return;
        EndBattle(false);
    }

    private void OnEnemyDead(CharController victim)
    {
        if (!_isBattleActive) return;
        EndBattle(true);
    }

    private void EndBattle(bool playerWin)
    {
        if (!_isBattleActive) return;
        _isBattleActive = false;
        if (_isExamMode)
        {
            StartCoroutine(ResolveExamRoutine(playerWin));
        }
        else
        {
            StartCoroutine(ResolveCombatRoutine(playerWin));
        }
    }

    private IEnumerator ResolveExamRoutine(bool playerWin)
    {
        float survivalTime = Mathf.Min(_examTimer, EXAM_TIME_LIMIT);

        float damageDealt = 0f;
        if (enemy != null)
        {
            float currentHP = enemy.hp.Current;
            damageDealt = enemy.hp.Max - currentHP;

            if (playerWin) damageDealt = enemy.hp.Max;
        }

        float survivalScore = CalculateSurvivalScore(survivalTime);
        float combatScore = CalculateCombatScore(damageDealt);
        float totalScore = survivalScore + combatScore;

        bool isPassed = totalScore >= 60f;

        Debug.Log($"[期末成绩单] 生存: {survivalTime:F1}s ({survivalScore:F1}分) | 伤害: {damageDealt:F0} ({combatScore:F1}分) | 总分: {totalScore:F1}");

        yield return new WaitForSeconds(3f);

        Cleanup();

        if (SemesterManager.Instance != null)
        {
            SemesterManager.Instance.OnExamFinished(totalScore, isPassed);
        }
    }

    private float CalculateSurvivalScore(float time)
    {
        return (time / EXAM_TIME_LIMIT) * 30f;
    }

    private float CalculateCombatScore(float damage)
    {
        float score;

        if (damage < 200f)
        {
            score = 30f * (damage / 200f);
        }
        else if (damage < 600f)
        {
            score = 30f + 40f * ((damage - 200f) / 400f);
        }
        else
        {
            score = 70f;
            float extraScore = (damage - 600f) / 50f;
            score += extraScore;
        }

        return Mathf.Min(score, 200f);
    }

    private IEnumerator ResolveCombatRoutine(bool playerWin)
    {
        if (SemesterManager.Instance != null && player != null)
        {
            int expGain = SemesterManager.Instance.CalculateCombatExp(playerWin, enemy);
            if (expGain > 0)
            {
                player.exp += expGain;
                Debug.Log($"[CombatManager] 结算经验: {expGain}");
                if (PopupManager.Instance != null)
                {
                    PopupManager.Instance.CreateExpPopup(expGain, player.transform.position);
                }
            }
        }
        yield return new WaitForSeconds(4f);
        Cleanup();
        SemesterManager.Instance.OnCombatFinished(playerWin);
    }

    public void Cleanup()
    {
        if (player != null) player.OnDead -= OnPlayerDead;
        if (enemy != null) enemy.OnDead -= OnEnemyDead;

        player = null;
        enemy = null;
        _isBattleActive = false;
        _isExamMode = false;
    }

    private void OnDisable()
    {
        Cleanup();
    }
}