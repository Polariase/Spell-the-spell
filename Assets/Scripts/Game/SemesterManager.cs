using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using SpellSystem;
using Player;
using Cinemachine;

public class SemesterManager : MonoBehaviour,IGameplayController
{
    public static SemesterManager Instance { get; private set; }

    [Header("配置数据")]
    public List<AvatarConfig> allAvatarConfigs;
    public AvatarConfig teacherAvatarConfig;

    [Header("Prefabs")]
    public GameObject playerPrefab;
    public GameObject npcPrefab;
    public GameObject teacherPrefab;
    
    [Header("场景引用")]
    public Transform rosterRoot;      
    public Transform playerSpawnPoint;
    public Transform enemySpawnPoint; 
    public Camera mainCamera;
    public CinemachineVirtualCamera combatCamera;
    public CombatManager combatManager;

    [Header("UI 面板引用")]
    public GameObject creationPanel;
    public GameObject hubPanel;     
    public GameObject gamePlayPanel;
    public GameObject combatRoot;

    [Header("运行时数据")]
    public int currentDay = 0;
    public int battlesFoughtToday = 0;
    public bool playerLostToday = false;
    public bool hasRetakenExam = false;

    public PlayerController pc;
    public List<NPCController> classmates = new();
    public List<string> teacherSpellIDs = new List<string> { "nilinzhinu", "leidian", "menghuo", "maosheng","jiliu","wanmei",
        "molisanchaji","moliliandao","molijufu","mofadun","shexing","weixing","manyue" };

    private NPCController _currentOpponent;
    private bool _isResolvingCombat = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            mainCamera = Camera.main;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        GameManager.Instance.RegisterController(this);
        if (pc == null)
        {
            EnterStateCreation();
        }
        combatManager = CombatManager.Instance;
        if (combatManager == null)
            Debug.Log("null combat");
    }

    public void OnSkipDayClicked()
    {
        EnterStateDream();
    }

    public void OnEnterDream()
    {
        creationPanel.SetActive(false);
        hubPanel.SetActive(false);
        gamePlayPanel.SetActive(false);
        combatRoot.SetActive(false);
        mainCamera.gameObject.SetActive(false);
        HideAllCharacters();
    }

    public void OnExitDream()
    {
        mainCamera.gameObject.SetActive(true);
        StartNewDay();
    }

    public void EnterStateCreation()
    {
        creationPanel.SetActive(true);
        hubPanel.SetActive(false);
        gamePlayPanel.SetActive(true);
        combatRoot.SetActive(false);
    }

    public void OnPlayerSelectedAvatar(AvatarConfig playerConfig, string playerName, NatureType nature, ElementType element)
    {
        List<AvatarConfig> remainingAvatars = new(allAvatarConfigs);
        remainingAvatars.Remove(playerConfig);
        ShuffleList(remainingAvatars);
        CharData playerData = GenerateCharData(
            id: "Player",
            config: playerConfig,
            isPlayer: true,
            name: playerName,
            nature: nature,
            element: element,
            difficulty: 1.0f
        );
        pc = SpawnCharacter(playerData).GetComponent<PlayerController>();

        classmates.Clear();
        for (int i = 0; i < remainingAvatars.Count; i++)
        {
            AvatarConfig npcConf = remainingAvatars[i];

            NatureType rndNature = (NatureType)Random.Range(0, System.Enum.GetValues(typeof(NatureType)).Length - 1); // 排除 Unidentifiable
            ElementType rndElement = (ElementType)Random.Range(1, 5); // 1-4 (排除 Normal,Dragon)
            float rndDiff = Random.Range(0.8f, 1.5f);

            CharData npcData = GenerateCharData(
                id: $"NPC_{i}",
                config: npcConf,
                isPlayer: false,
                name: $"{npcConf.race}同学",
                nature: rndNature,
                element: rndElement,
                difficulty: rndDiff
            );

            NPCController npcCtrl = SpawnCharacter(npcData).GetComponent<NPCController>();
            classmates.Add(npcCtrl);
        }

        currentDay = 0;
        EnterStateDream();
    }


    public void EnterStateDream()
    {
        GameManager.Instance.ChangeState(GameState.Dream);
    }


    public void StartNewDay()
    {
        currentDay++;
        battlesFoughtToday = 0;
        playerLostToday = false;

        if (pc != null)
        {
            pc.hp.FullRecovery();
            pc.mp.FullRecovery();
            pc.sp.FullRecovery();
            pc.race.Reset();
        }

        foreach (var npc in classmates)
        {
            if (npc != null)
            {
                npc.isDefeatedToday = false;
                if (currentDay > 1)
                    npc.Grow(currentDay);
            }
        }

        if (currentDay >= 7)
        {
            PrepareExamHub();
        }
        else
        {
            EnterStateHub();
        }
    }

    public void EnterStateHub()
    {
        creationPanel.SetActive(false);
        hubPanel.SetActive(true);
        gamePlayPanel.SetActive(true);
        combatRoot.SetActive(false);

        HideAllCharacters();

        GameManager.Instance.ChangeState(GameState.Hub);
    }

    private void PrepareExamHub()
    {
        creationPanel.SetActive(false);
        hubPanel.SetActive(false);
        gamePlayPanel.SetActive(false);
        combatRoot.SetActive(false);

        foreach (var npc in classmates)
        {
            if (npc != null)
            {
                Destroy(npc.gameObject);
            }
        }

        classmates.Clear();

        SpawnTeacher();

        hubPanel.SetActive(true);
        gamePlayPanel.SetActive(true);

        GameManager.Instance.ChangeState(GameState.Hub);
    }

    private void SpawnTeacher()
    {
        CharData teacherData = new CharData
        {
            id = "FinalBoss_Teacher",
            characterName = "严厉的导师",
            isPlayer = false,
            avatarConfig = teacherAvatarConfig,
            natureType = NatureType.Unidentifiable,
            majorElementType = ElementType.Dragon,
            aiDifficulty = 3f,
            initialSegmentIDs = new List<string>(teacherSpellIDs)
        };

        GameObject obj = Instantiate(teacherPrefab, rosterRoot);
        obj.name = teacherData.id;

        NPCController teacherCtrl = obj.GetComponent<NPCController>();
        teacherCtrl.Initialize(teacherData, true);

        obj.SetActive(false);

        classmates.Add(teacherCtrl);
    }

    public void SelectOpponent(NPCController opponent)
    {
        _currentOpponent = opponent;
        EnterStateCombat();
    }

    private void EnterStateCombat()
    {
        _isResolvingCombat = false;
        creationPanel.SetActive(false);
        hubPanel.SetActive(false);
        gamePlayPanel.SetActive(false);
        combatRoot.SetActive(true);
        if (HUDManager.Instance != null)
        {
            HUDManager.Instance.Setup(pc);
        }
        pc.gameObject.SetActive(true);
        pc.transform.position = playerSpawnPoint.position;
        pc.mp.FullRecovery();
        pc.sp.FullRecovery();
        pc.ForceResetState();
        combatCamera.Follow = pc.transform;
        _currentOpponent.gameObject.SetActive(true);
        UnityEngine.AI.NavMeshAgent agent = _currentOpponent.GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null)
        {
            agent.Warp(enemySpawnPoint.position);
        }
        else
        {
            _currentOpponent.transform.position = enemySpawnPoint.position;
        }
        _currentOpponent.ResetBattleState();
        bool isExam = currentDay >= 7;
        combatManager.SetupBattle(pc, _currentOpponent, isExam);

        GameManager.Instance.ChangeState(GameState.Gameplay);
    }

    public void OnCombatFinished(bool playerWin)
    {
        if (_isResolvingCombat) return;
        _isResolvingCombat = true;
        battlesFoughtToday++;
        pc.ClearSpells();
        _currentOpponent.ClearSpells();

        if (playerWin)
        {
                _currentOpponent.isDefeatedToday = true;
        }
        else
        {
            playerLostToday = true;
        }
        if (HUDManager.Instance != null)
        {
            HUDManager.Instance.Cleanup();
        }

        HideAllCharacters();

        if (playerLostToday || battlesFoughtToday >= 4)
        {
            if (playerLostToday)
            {
                StartNewDay();
            }
            else
            {
                EnterStateDream();
            }
        }
        else
        {
            EnterStateHub();
        }
    }

    public void OnExamFinished(float totalScore, bool isPassed)
    {
        if (_isResolvingCombat) return;
        _isResolvingCombat = true;

        HideAllCharacters();
        if (HUDManager.Instance != null) HUDManager.Instance.Cleanup();

        Debug.Log($"考试结束判定：分数 {totalScore}, 及格? {isPassed}, 已补考? {hasRetakenExam}");

        if (isPassed)
        {
            // 及格 -> 游戏通关
            ShowGameOverScreen(totalScore, true);
        }
        else
        {
            // 不及格
            if (!hasRetakenExam)
            {
                // 没补考过 -> 触发补考 (进入下一天)
                Debug.Log("不及格，进入补考流程...");
                hasRetakenExam = true;

                StartNewDay();
            }
            else
            {
                ShowGameOverScreen(totalScore, false);
            }
        }
    }

    private void ShowGameOverScreen(float score, bool isPassed)
    {
        if (GameOverUI.Instance != null)
        {
            GameOverUI.Instance.Show(score, isPassed);
        }
    }

    public int CalculateCombatExp(bool isWin, NPCController opponent)
    {
        if (opponent == null) return 0;

        float baseExp = 200f + ((currentDay - 1) * 20f);

        float raceMult = opponent.raceType switch
        {
            RaceType.Demon => 1.2f,
            RaceType.Fairy => 0.9f,
            RaceType.Human => 1f,
            RaceType.Teacher => 666f,
            _ => 1f
        };

        float finalExp = baseExp * raceMult;

        if (isWin)
        {
            return Mathf.RoundToInt(finalExp);
        }
        else
        {
            float hpLostRatio = 1.0f - opponent.hp.fillAmount;
            hpLostRatio = Mathf.Clamp01(hpLostRatio);
            finalExp = finalExp * 0.6f * hpLostRatio;
            return Mathf.RoundToInt(finalExp);
        }
    }

    private void HideAllCharacters()
    {
        pc.ResetLayerAndPhysics();
        pc.gameObject.SetActive(false);
        foreach (var npc in classmates)
        {
            npc.ResetLayerAndPhysics();
            if (npc) npc.gameObject.SetActive(false);
        }
    }

    private CharController SpawnCharacter(CharData data)
    {
        GameObject prefab = data.isPlayer ? playerPrefab : npcPrefab;

        GameObject obj = Instantiate(prefab, rosterRoot);
        obj.name = data.id;

        CharController ctrl = obj.GetComponent<CharController>();

        ctrl.Initialize(data);

        obj.SetActive(false);
        return ctrl;
    }

    private CharData GenerateCharData(string id, AvatarConfig config, bool isPlayer, string name, NatureType nature, ElementType element, float difficulty)
    {
        CharData data = new()
        {
            id = id,
            characterName = name,
            isPlayer = isPlayer,
            avatarConfig = config,
            natureType = nature,
            majorElementType = element,
            aiDifficulty = difficulty,
        };
        

        string elementSegmentID = GetInitialElementSegmentID(element);

        data.initialSegmentIDs = new List<string>
        {
            "modan",
            "mojian",
            elementSegmentID
        };

        return data;
    }

    private string GetInitialElementSegmentID(ElementType type)
    {
        return type switch
        {
            ElementType.Fire => "huohua",
            ElementType.Water => "shuiliu",
            ElementType.Grass => "feiye",
            ElementType.Electric => "dianguang",
            ElementType.Dragon => "longxi",
            _ => "pingfan"
        };
    }

    private void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int rowIndex = Random.Range(i, list.Count);
            list[i] = list[rowIndex];
            list[rowIndex] = temp;
        }
    }
}