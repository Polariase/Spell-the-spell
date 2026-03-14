using SpellSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.HableCurve;


public abstract class CharController : MonoBehaviour, IHittable
{
    public Rigidbody2D rb;
    public CharAnimation anim;
    public SpriteRenderer sprite;
    public CharVisual visual;
    public Vector2 moveDir;
    public string charName;
    public int charLv = 1;
    public CharStat hp = new(200);
    public CharStat mp = new(200);
    public CharStat sp = new(3);
    public float jumpCost = 3f;
    public float jumpSpeedScale = 2.5f;
    public float jumpDuration = 0.334f;
    public float invulnerableTimer = 0f;
    public bool isInvulnerable = false;
    public string originalLayer;
    public string invLayer;
    public int exp = 300;
    public ElementType majorType;
    public RaceType raceType;
    public Race race;
    public NatureType natureType;
    public Nature nature;
    public Spell[] ownedSpells;
    public Dictionary<Arcana, int> knownArcana;
    public Dictionary<Trail, int> knownTrail;
    public Dictionary<Modifier, int> knownModifier;
    public Dictionary<Element, int> knownElement;
    public bool isDummy;
    public event Action<CharController> OnDead;
    public virtual bool Controllable => GameManager.Instance.GamePlaying || GameManager.Instance.CurrentState == GameState.MainMenu;
    public bool CanAct => !anim.Chant && !anim.Jump && !anim.Dead && !isDummy && Controllable;

    public int HP
    {
        get => (int)hp.Current;
        set
        {
            hp.Current = value;
        }
    }

    public int MP
    {
        get => (int)mp.Current;
        set
        {
            mp.Current = value;
        }
    }

    public float SP
    {
        get => sp.Current;
        set
        {
            sp.Current = value;
        }
    }

    public float Speed
    {
        get
        {
            float baseSpeed = race?.CurrentSpeed ?? 4f;
            float natureScale = nature?.speedScale ?? 1f;
            return baseSpeed * natureScale;
        }
    }

    public virtual bool CanLearnSegment(SpellSegment seg)
    {
        return seg.educable >= 1;
    }

    public List<SpellSegment> GetUnknownSegments()
    {
        List<SpellSegment> result = new();

        foreach (var kvp in SegmentMap.map)
        {
            SpellSegment seg = kvp.Value;

            if (seg is Error || seg.educable == 0) continue;

            if (!CanLearnSegment(seg)) continue;

            if (GetLevel(seg) < 0)
            {
                result.Add(seg);
            }
        }
        return result;
    }

    public List<SpellSegment> GetAllKnownSegments()
    {
        List<SpellSegment> list = new();
        if (knownArcana != null) list.AddRange(knownArcana.Keys);
        if (knownElement != null) list.AddRange(knownElement.Keys);
        if (knownTrail != null) list.AddRange(knownTrail.Keys);
        if (knownModifier != null) list.AddRange(knownModifier.Keys);
        return list;
    }

    public void LearnSegment(SpellSegment seg)
    {
        if (seg == null) return;

        if (GetLevel(seg) >= 0) return;
        if (!CanLearnSegment(seg)) return;

        int startLv = 0;
        switch (seg.segmentType)
        {
            case SegmentType.Arcana: knownArcana.TryAdd(seg as Arcana, startLv); break;
            case SegmentType.Element: knownElement.TryAdd(seg as Element, startLv); break;
            case SegmentType.Trail: knownTrail.TryAdd(seg as Trail, startLv); break;
            case SegmentType.Modifier: knownModifier.TryAdd(seg as Modifier, startLv); break;
        }
        Debug.Log($"{charName} 学会了: {seg.segmentName}");
    }

    public virtual void Initialize(CharData data,bool maxLv = false)
    {
        gameObject.name = data.id;
        charName = data.id;
        raceType = data.avatarConfig.race;
        if (!maxLv)
            sprite.sprite = data.avatarConfig.portrait;
        natureType = data.natureType;
        majorType = data.majorElementType;
        exp = 300;
        isDummy = false;

        if (this is NPCController npc)
        {
            npc.difficulty = data.aiDifficulty;
        }

        InitializeRace();
        InitializeNature();
        race.Injection(this);

        LearnInitialSegments(data.initialSegmentIDs, maxLv);
    }

    public void ResetLayerAndPhysics()
    {
        if (!string.IsNullOrEmpty(originalLayer))
        {
            gameObject.layer = LayerMask.NameToLayer(originalLayer);
        }

        ClearInvulnerable();
        rb.velocity = Vector2.zero;
        Animator animatorComponent = sprite.GetComponent<Animator>();

        animatorComponent.Rebind();
    }

    public void ClearSpells()
    {
        for (int i = 0; i < ownedSpells.Length; i++)
        {
            ownedSpells[i] = null;
        }
    }

    private void LearnInitialSegments(List<string> segmentIDs, bool maxLv = false)
    {
        knownArcana.Clear();
        knownElement.Clear();
        knownTrail.Clear();
        knownModifier.Clear();

        if (segmentIDs == null) return;

        foreach (string id in segmentIDs)
        {
            SpellSegment seg = SegmentMap.Get(id);

            if (seg != null)
            {
                int startLv = 0; // 默认为 Lv0
                if (maxLv)
                    startLv = seg.maxLevel;

                // 根据类型加入对应的字典
                switch (seg.segmentType)
                {
                    case SegmentType.Arcana:
                        if (seg is Arcana a) knownArcana.TryAdd(a, startLv);
                        break;
                    case SegmentType.Element:
                        if (seg is Element e) knownElement.TryAdd(e, startLv);
                        break;
                    case SegmentType.Trail:
                        if (seg is Trail t) knownTrail.TryAdd(t, startLv);
                        break;
                    case SegmentType.Modifier:
                        if (seg is Modifier m) knownModifier.TryAdd(m, startLv);
                        break;
                }
            }
            else
            {
                Debug.LogWarning($"初始化警告：找不到 ID 为 '{id}' 的法术片段。请检查 SegmentMap 或 ID 拼写。");
            }
        }
    }

    public T RandomSegment<T>(Dictionary<T, int> segments) where T : SpellSegment
    {
        if (segments == null || segments.Count == 0) return null;

        return segments.Keys.ElementAt(UnityEngine.Random.Range(0, segments.Count));
    }

    protected void Move()
    {
        if (anim.Jump)
            return;
        if (anim.Chant || anim.Dead || isDummy || !Controllable)
            moveDir = Vector2.zero;
        else
        {
            SetMoveDir();
        }
        if (moveDir == Vector2.zero)
        {
            anim.SetMove(false);
            rb.velocity = moveDir;
        }
        else
        {
            Transform holder = sprite.transform.parent.transform;
            if (moveDir.x < 0 && holder.localScale.x > 0)
                holder.localScale = new Vector3(-1, 1, 1);
            else if (moveDir.x > 0 && holder.localScale.x < 0)
                holder.localScale = new Vector3(1, 1, 1);
            rb.velocity = moveDir * Speed;
            anim.SetMove(true);
        }
    }

    protected virtual void SetMoveDir()
    {
        Debug.LogWarning("default setmovedir");
        moveDir = Vector2.zero;
    }

    public bool Hurt(int damage)
    {
        if (anim.Dead || isInvulnerable)
            return false;
        visual.TriggerFlash();
        if (!CostHP(damage))
        {
            if (race.TryPreventDeath())
                return false;
            anim.SetDead(true);
            rb.velocity = Vector2.zero;
            OnDeathLogic();
            gameObject.layer = LayerMask.NameToLayer("Dead");
            return true;
        }
        return false;
    }

    protected virtual void OnDeathLogic()
    {
        ClearInvulnerable();
        OnDead?.Invoke(this);
    }

    public bool CostHP(int value, bool forced = true)
    {
        if (nature != null)
            return nature.TryCost(hp, value, forced);
        return hp.Cost(value, forced);
    }

    public void RestoreHP(int value)
    {
        if (anim.Dead)
            return;
        hp.Restore(value);
    }

    public bool CostMP(int value, bool forced = false)
    {
        if (nature != null)
            return nature.TryCost(mp, value, forced);
        return mp.Cost(value, forced);
    }

    public bool CostMP(SpellSegment seg, bool forced = false)
    {
        int lv = GetLevel(seg);
        if (lv < 0)
            return false;
        int cost = seg.GetCost(lv);
        if (nature != null)
            return nature.TryCost(mp, cost, forced);
        return mp.Cost(cost, forced);
    }

    public void RestoreMP(int value)
    {
        mp.Restore(value);
    }

    public bool CostSP(float value, bool forced = false)
    {
        if (nature != null)
            return nature.TryCost(sp, value, forced);
        return sp.Cost(value, forced);
    }

    public void RestoreSP(float value)
    {
        sp.Restore(value);
    }

    public int TryUpgradeSegment(SpellSegment seg)
    {
        if (seg == null || seg.educable == 0) return 3;

        int currentLv = GetLevel(seg);
        int nextLv = currentLv < 0 ? 0 : currentLv + 1;

        if (nextLv > seg.maxLevel) return 2;

        int cost = seg.ExpCostAtLevel(nextLv);
        if (exp < cost) return 1;

        exp -= cost;

        if (seg is Arcana arcana)
        {
            if (knownArcana.ContainsKey(arcana)) knownArcana[arcana]++;
            else knownArcana.Add(arcana, 0);
        }
        else if (seg is Trail trail)
        {
            if (knownTrail.ContainsKey(trail)) knownTrail[trail]++;
            else knownTrail.Add(trail, 0);
        }
        else if (seg is Modifier modifier)
        {
            if (knownModifier.ContainsKey(modifier)) knownModifier[modifier]++;
            else knownModifier.Add(modifier, 0);
        }
        else if (seg is Element element)
        {
            if (knownElement.ContainsKey(element)) knownElement[element]++;
            else knownElement.Add(element, 0);
        }

        Debug.Log($"升级成功: {seg.segmentName} -> Lv.{nextLv}, 消耗 {cost} EXP, 剩余 {exp}");
        return 0;
    }

    public int TotalKnownSegmentCount()
    {
        return knownArcana.Count + knownTrail.Count + knownElement.Count + knownModifier.Count;
    }

    protected void Elapse(float time)
    {
        if (anim.Dead)
            return;
        if (isInvulnerable && invulnerableTimer > 0)
            invulnerableTimer -= time;
        if (isInvulnerable && invulnerableTimer <= 0)
            ClearInvulnerable();
        race?.Recover(time);
    }


    public void SetInvulnerable(float time)
    {
        if (time < invulnerableTimer || anim.Dead)
            return;
        invulnerableTimer = time;
        isInvulnerable = true;
        gameObject.layer = LayerMask.NameToLayer(invLayer);
    }

    protected void ClearInvulnerable()
    {
        invulnerableTimer = 0;
        isInvulnerable = false;
        gameObject.layer = LayerMask.NameToLayer(originalLayer);
    }

    public bool PerformJump(Vector2 moveDir)
    {
        if (!CanAct || !CostSP(jumpCost))
            return false;
        SetInvulnerable(jumpDuration);
        StartCoroutine(JumpCoroutine(moveDir));
        return true;
    }

    private IEnumerator JumpCoroutine(Vector2 moveDir)
    {
        anim.SetJump(true);
        float elapsed = 0f;
        while (elapsed < jumpDuration)
        {
            elapsed += Time.deltaTime;
            rb.velocity = Speed * jumpSpeedScale * moveDir;
            yield return null;
        }
        anim.SetJump(false);
    }

    protected void InitializeRace()
    {
        race = raceType switch
        {
            RaceType.Human => new Human(),
            RaceType.Fairy => new Fairy(),
            RaceType.Demon => new Demon(),
            RaceType.Teacher => new Teacher(),
            _ => new Human()
        };
    }

    protected void InitializeNature()
    {
        nature = natureType switch
        {
            NatureType.Hardy => Hardy.Instance,
            NatureType.Brave => Brave.Instance,
            NatureType.Careful => Careful.Instance,
            NatureType.Calm => Calm.Instance,
            NatureType.Hasty => Hasty.Instance,
            NatureType.Timid => Timid.Instance,
            _ => Hardy.Instance
        };
    }


    protected virtual void Awake()
    {
        sprite = GetComponentInChildren<SpriteRenderer>();
        visual = GetComponentInChildren<CharVisual>();
        anim = GetComponent<CharAnimation>();
        rb = GetComponent<Rigidbody2D>();
        originalLayer = LayerMask.LayerToName(gameObject.layer);
        invLayer = "NPCInv";
        ownedSpells = new Spell[4];
        knownArcana = new();
        knownElement = new();
        knownModifier = new();
        knownTrail = new();
        InitializeNature();
    }

    protected void Start()
    {
        hp.FullRecovery();
        mp.FullRecovery();
        sp.FullRecovery();
        InitializeRace();
        race.Injection(this);
        visual.TriggerDissolve(0);
    }

    protected void FixedUpdate()
    {
        if (!Controllable)
            return;
        Move();
    }

    protected void Update()
    {
        if (!Controllable)
        {
            return;
        }
        Elapse(Time.deltaTime);
        hp.UpdateLogic(Time.deltaTime);
        mp.UpdateLogic(Time.deltaTime);
        sp.UpdateLogic(Time.deltaTime);
        OnUpdateLogic();
    }

    protected virtual void OnUpdateLogic() { }

    public void AcquireNewSpell(int index, Spell spell)
    {
        ownedSpells[index] = spell;
    }

    public void DisposeSpell(int index)
    {
        ownedSpells[index] = null;
    }

    public void DisposeSpell(Spell spell)
    {
        for (int i = 0; i < ownedSpells.Length; i++)
        {
            if (spell == ownedSpells[i])
            {
                DisposeSpell(i);
                return;
            }
        }
    }

    public void LearnAllAvailableSegments(int defaultLevel = 0)
    {
        knownArcana.Clear();
        knownTrail.Clear();
        knownModifier.Clear();
        knownElement.Clear();

        foreach (SpellSegment segment in SegmentMap.map.Values)
        {
            if (segment.educable == 0)
                continue;
            if (this is NPCController && segment.educable > 1)
                continue;

            switch (segment.segmentType)
            {
                case SegmentType.Arcana:
                    if (segment is Arcana arcana)
                        knownArcana.Add(arcana, defaultLevel);
                    break;

                case SegmentType.Trail:
                    if (segment is Trail trail)
                        knownTrail.Add(trail, defaultLevel);
                    break;

                case SegmentType.Modifier:
                    if (segment is Modifier modifier)
                        knownModifier.Add(modifier, defaultLevel);
                    break;

                case SegmentType.Element:
                    if (segment is Element element)
                        knownElement.Add(element, defaultLevel);
                    break;

                default:
                    break;
            }
        }
        
        Debug.Log($"{name} 已经学会了所有可用的法术片段！");
    }

    public void LearnAllSegments(int defaultLevel = 0)
    {
        knownArcana.Clear();
        knownTrail.Clear();
        knownModifier.Clear();
        knownElement.Clear();

        foreach (SpellSegment segment in SegmentMap.map.Values)
        {
            switch (segment.segmentType)
            {
                case SegmentType.Arcana:
                    if (segment is Arcana arcana)
                        knownArcana.Add(arcana, defaultLevel);
                    break;

                case SegmentType.Trail:
                    if (segment is Trail trail)
                        knownTrail.Add(trail, defaultLevel);
                    break;

                case SegmentType.Modifier:
                    if (segment is Modifier modifier)
                        knownModifier.Add(modifier, defaultLevel);
                    break;

                case SegmentType.Element:
                    if (segment is Element element)
                        knownElement.Add(element, defaultLevel);
                    break;

                default:
                    break;
            }
        }

        Debug.Log($"{name} 已经参透万物！");
    }

    public bool IsSegmentKnown(SpellSegment seg)
    {
        if (seg == null) return false;

        return seg.segmentType switch
        {
            SegmentType.Arcana => seg is Arcana a && knownArcana.TryGetValue(a, out int l1) && l1 >= 0,
            SegmentType.Trail => seg is Trail t && knownTrail.TryGetValue(t, out int l2) && l2 >= 0,
            SegmentType.Modifier => seg is Modifier m && knownModifier.TryGetValue(m, out int l3) && l3 >= 0,
            SegmentType.Element => seg is Element e && knownElement.TryGetValue(e, out int l4) && l4 >= 0,
            _ => false
        };
    }

    public int GetLevel(SpellSegment segment)
    {
        if (segment == null) return -1;

        if (segment is Error) return 0;
        if (segment is Arcana a && knownArcana.TryGetValue(a, out int l1)) return l1;
        if (segment is Trail t && knownTrail.TryGetValue(t, out int l2)) return l2;
        if (segment is Modifier m && knownModifier.TryGetValue(m, out int l3)) return l3;
        if (segment is Element e && knownElement.TryGetValue(e, out int l4)) return l4;

        return -1;
    }

    public virtual HitResult TakeDamage(in AttackData data)
    {
        if (anim.Dead || isInvulnerable)
            return new() { damageDealt = 0, target = this, hitCost = 0, targetDied = false };
        float elementScale = ElementManager.TypeScale(data.elementType, majorType);
        float natureScale = nature?.hurtScale ?? 1f;
        float raceScale = race?.HurtScale ?? 1f;
        int scaledDamage = Mathf.RoundToInt(data.damage * natureScale * raceScale * elementScale);
        bool targetDied = Hurt(scaledDamage);
        int hitCost = 1;
        HitResult result = new()
        {
            target = this,
            targetDied = targetDied,
            hitCost = hitCost,
            damageDealt = scaledDamage
        };
        if (scaledDamage <= 0)
            return result;
        PopupData popupData;
        if (elementScale == 1)
        {
            popupData = PopupManager.DAMAGE_POPUP;
        }
        else if (elementScale < 1)
        {
            popupData = PopupManager.WEAK_DAMAGE_POPUP;
        }
        else
        {
            popupData = PopupManager.EFFECTIVE_DAMAGE_POPUP;
        }
        PopupManager.Instance.CreateDamagePopup(popupData, scaledDamage, transform.position);
        if (!targetDied)
        {
            race.AfterTakeDamage();
        }
        return result;
    }
}
