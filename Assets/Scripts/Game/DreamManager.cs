using MyPool;
using Player;
using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DreamManager : MonoBehaviour
{
    public static DreamManager Instance { get; private set; }

    public Dictionary<SpellSegment, SegmentEntity> entities = new();
    public Transform dreamEntrance;
    public float minRadius = 10.0f;
    public float ringSpacing = 9.0f;
    public float itemSpacing = 9.0f;
    public int dailyInspirationCount = 3;

    private Dictionary<SpellSegment, int> _segmentIndices = new();
    private List<int> _freeIndices = new();
    private EntityPool _pool;
    private int _nextPlaceIndex = 0;

    public bool Need2Update => entities.Count != PlayerController.Instance.TotalKnownSegmentCount();

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        dreamEntrance = GameObject.FindWithTag("DreamEntrance").transform;
        _pool = PoolManager.Instance.entity;
        Shader.SetGlobalFloat(Shader.PropertyToID("_WaveRadius"), 0f);
        dreamEntrance.gameObject.SetActive(false);
    }

    private void Update()
    {
        if(Keyboard.current.qKey.wasPressedThisFrame)
        {
            SpawnKnownSpells();
        }
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            SpawnDailyInspirations();
        }
    }

    public void OnEnterDream()
    {
        dreamEntrance.gameObject.SetActive(true);
        Shader.SetGlobalFloat(Shader.PropertyToID("_WaveRadius"), 0f);
        // 1. 生成已掌握的技能 (Known Spells)
        SpawnKnownSpells();

        // 2. 生成今日的灵感 (New Spells)
        SpawnDailyInspirations();

        // 3. 生成/重置梦境玩家位置
        ResetDreamPlayer();
    }

    public void ResetDreamPlayer()
    {
        DreamPlayerController.Instance.transform.localPosition = Vector3.zero;
    }

    public void OnExitDream()
    {
        CleanupUnlearnedEntities();
        Shader.SetGlobalFloat(Shader.PropertyToID("_WaveRadius"), 0f);
        dreamEntrance.gameObject.SetActive(false);
    }

    private void SpawnKnownSpells()
    {
        var pc = PlayerController.Instance;
        if (pc == null) return;

        foreach (var kvp in pc.knownArcana) TrySpawn(kvp.Key);
        foreach (var kvp in pc.knownTrail) TrySpawn(kvp.Key);
        foreach (var kvp in pc.knownElement) TrySpawn(kvp.Key);
        foreach (var kvp in pc.knownModifier) TrySpawn(kvp.Key);
    }

    private void SpawnDailyInspirations()
    {
        var pc = PlayerController.Instance;
        if (pc == null) return;
        List<SpellSegment> potentialSpells = pc.GetUnknownSegments();
        for (int i = potentialSpells.Count - 1; i >= 0; i--)
        {
            if (entities.ContainsKey(potentialSpells[i]))
            {
                potentialSpells.RemoveAt(i);
            }
        }
        int spawnCount = 0;
        while (spawnCount < dailyInspirationCount && potentialSpells.Count > 0)
        {
            int rndIndex = Random.Range(0, potentialSpells.Count);
            SpellSegment picked = potentialSpells[rndIndex];

            TrySpawn(picked);

            potentialSpells.RemoveAt(rndIndex);
            spawnCount++;
        }
    }

    public void ExitButton()
    {
        GameManager.Instance.ChangeState(GameState.Gameplay);
    }

    private void CleanupUnlearnedEntities()
    {
        // 我们需要一个临时列表来存要删除的 Key，因为不能在遍历 Dictionary 时修改它
        List<SpellSegment> toRemove = new();

        foreach (var kvp in entities)
        {
            SpellSegment seg = kvp.Key;
            // 检查等级，如果小于 0 (未习得)
            if (PlayerController.Instance.GetLevel(seg) < 0)
            {
                toRemove.Add(seg);
            }
        }

        // 执行删除
        foreach (var seg in toRemove)
        {
            if (_segmentIndices.TryGetValue(seg, out int index))
            {
                _freeIndices.Add(index);
                _segmentIndices.Remove(seg);
            }
            SegmentEntity entity = entities[seg];
            ReleaseEntity(entity);
            entities.Remove(seg);
        }
    }

    public void ReleaseEntity(SegmentEntity entity)
    {
        entity.ReleaseInfoText();
        _pool.Release(entity.gameObject, entity.GetComponent<PoolItem>().key);
    }

    private void TrySpawn(SpellSegment seg)
    {
        if (entities.ContainsKey(seg)) return;

        int indexToUse;

        if (_freeIndices.Count > 0)
        {
            _freeIndices.Sort();
            indexToUse = _freeIndices[0];
            _freeIndices.RemoveAt(0);
        }
        else
        {
            indexToUse = _nextPlaceIndex;
            _nextPlaceIndex++;
        }

        if (_segmentIndices.ContainsKey(seg)) _segmentIndices[seg] = indexToUse;
        else _segmentIndices.Add(seg, indexToUse);
        Vector3 localSpawnPos = CalculateNextLocalPosition(indexToUse);

        GameObject obj = _pool.Get("Entity");
        obj.transform.SetParent(dreamEntrance, false);
        obj.transform.localPosition = localSpawnPos;
        SegmentEntity entityScript = obj.GetComponent<SegmentEntity>();
        if (entityScript != null)
        {
            entityScript.Initialize(seg);
        }

        entities.Add(seg, entityScript);
    }

    private Vector3 CalculateNextLocalPosition(int index)
    {
        Vector3 center = Vector3.zero;
        int currentRing = 0;
        int totalPreviousItems = 0;

        while (true)
        {
            float currentR = minRadius + (currentRing * ringSpacing);
            float circumference = 2 * Mathf.PI * currentR;
            int itemsInCurrentRing = Mathf.FloorToInt(circumference / itemSpacing);
            if (itemsInCurrentRing < 1) itemsInCurrentRing = 1;

            if (index < totalPreviousItems + itemsInCurrentRing)
            {
                int indexInRing = index - totalPreviousItems;
                float anglePerItem = 360f / itemsInCurrentRing;
                float angle = indexInRing * anglePerItem;
                float rad = angle * Mathf.Deg2Rad;

                float x = Mathf.Cos(rad) * currentR;
                float y = Mathf.Sin(rad) * currentR;

                return center + new Vector3(x, y, 0);
            }

            totalPreviousItems += itemsInCurrentRing;
            currentRing++;
        }
    }
}
