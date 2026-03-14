using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Text;
using SpellSystem;
using Player;
using UnityEngine.UI;

public class DreamUIManager : MonoBehaviour
{
    public static DreamUIManager Instance { get; private set; }
    public GameObject detail;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI typeText;
    public TextMeshProUGUI statsText;
    public TextMeshProUGUI descText;
    public Button upgradeButton;
    public TextMeshProUGUI upgradeBtnText;
    public TextMeshProUGUI playerExpText;

    public SpellSegment currentSeg;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            playerExpText = transform.Find("Exp/ExpText").GetComponent<TextMeshProUGUI>();
            playerExpText.SetText("Exp: {0}", PlayerController.Instance.exp);
            detail = transform.Find("Detail").gameObject;
            titleText = detail.transform.Find("Title").GetComponent<TextMeshProUGUI>();
            typeText = detail.transform.Find("Type").GetComponent<TextMeshProUGUI>();
            statsText = detail.transform.Find("ScrollView/Viewport/Content/Stats").GetComponent<TextMeshProUGUI>();
            descText = detail.transform.Find("ScrollView/Viewport/Content/Desc").GetComponent<TextMeshProUGUI>();
            upgradeButton = detail.transform.Find("Upgrade").GetComponent<Button>();
            upgradeButton.onClick.AddListener(OnUpgradeClicked);
            upgradeBtnText = upgradeButton.transform.Find("UpgradeText").GetComponent<TextMeshProUGUI>();
            detail.SetActive(false);
        }
        else
        {
            Destroy(this);
        }
    }

    public void ShowDetail(SpellSegment seg)
    {
        if (seg == null) return;
        currentSeg = seg;
        RefreshDetail();
        detail.SetActive(true);
    }

    public void ToggleDetail(SpellSegment seg)
    {
        // 1. 如果面板是开着的，并且当前显示的正是传入的这个 segment
        if (detail.activeSelf && currentSeg == seg)
        {
            // 关闭面板
            TryCloseDetail();
        }
        // 2. 否则（面板关着，或者面板开着但显示的是另一个技能）
        else
        {
            // 显示/切换面板
            ShowDetail(seg);
        }
    }

    private void RefreshDetail()
    {
        if (currentSeg == null) return;
        int currentLevel = PlayerController.Instance.GetLevel(currentSeg);
        titleText.text = currentSeg.segmentName;
        typeText.text = currentSeg.SegmentTypeName();
        int statsPreviewLv = currentLevel < 0 ? 0 : currentLevel;// 如果未习得，预览 Lv.0 的数据；否则显示当前等级数据
        statsText.text = GenerateStatsInfo(currentSeg, statsPreviewLv);
        if (currentLevel < 0)
            descText.text = "<color=red>[未习得]</color>";
        else
            descText.text = $"<color=green>[当前等级: {currentLevel}]</color>";
        playerExpText.SetText("Exp: {0}", PlayerController.Instance.exp);
        UpdateUpgradeButton(currentLevel);
    }

    private void UpdateUpgradeButton(int currentLevel)
    {
        if (upgradeButton == null) return;
        if (currentSeg.educable == 0)
        {
            upgradeButton.interactable = false;
            upgradeBtnText.text = "不可升级";
            return;
        }

        int nextLv = currentLevel < 0 ? 0 : currentLevel + 1;

        if (nextLv > currentSeg.maxLevel)
        {
            upgradeButton.interactable = false;
            upgradeBtnText.text = $"<color=#1daf00>完全掌握</color>";
            return;
        }

        int cost = currentSeg.ExpCostAtLevel(nextLv);
        bool canAfford = PlayerController.Instance.exp >= cost;

        upgradeButton.interactable = canAfford;

        string colorHex = canAfford ? "#1daf00" : "#ff1111";
        string actionName = currentLevel < 0 ? "学习" : "升级";

        upgradeBtnText.text = $"{actionName}\n<color={colorHex}><size=80%>{cost} EXP</size></color>";
    }

    private void OnUpgradeClicked()
    {
        if (currentSeg == null) return;

        int result = PlayerController.Instance.TryUpgradeSegment(currentSeg);

        if (result == 0)
        {
            RefreshDetail();
            SegmentEntity entity = DreamManager.Instance.entities[currentSeg];
            entity.CheckNewStatus();
            entity.ExpandWave();
        }
        else if (result == 1)
        {
            Debug.Log("经验不足！");
        }
    }

    public void TryCloseDetail()
    {
        detail.SetActive(false);
        currentSeg = null;
    }

    private string GenerateStatsInfo(SpellSegment seg, int lv)
    {
        StringBuilder sb = new();

        if (seg.educable != 0 && lv < seg.maxLevel)
        {
            sb.AppendLine($"<color=#FFD700>升级消耗:</color> {seg.ExpCostAtLevel(lv + 1)} <size=80%>EXP</size>");
        }
        else
        {
            sb.AppendLine($"<color=red>[不可升级]</color>");
        }

        switch (seg)
        {
            case Arcana arcana:
                AppendArcanaStats(sb, arcana, lv);
                break;

            case Element elem:
                sb.AppendLine($"<color=#00BFFF>元素属性:</color> {elem.elementType}");
                sb.AppendLine($"<color=#00BFFF>元素系数:</color> {elem.elementScale:P0}"); // 显示为百分比，如 120%
                break;

            case Trail trail:
                sb.AppendLine($"<color=#FFA500>轨迹模式:</color> {(trail.absolute ? "绝对轨迹" : "相对轨迹")}");
                break;

            case Error:
                sb.AppendLine($"<color=#FF4500>错误类型:</color> {seg.segmentName}");
                break;
        }

        // --- 3. 统一处理所有实现了 ISpellModifier 接口的加成 ---
        // Modifier, Element, Error 以及部分 Trail (如 Snake, Satellite) 都实现了此接口
        if (seg is ISpellModifier mod)
        {
            AppendModifierStats(sb, mod, lv);
        }

        // --- 4. 冲突组信息 (可选) ---
        if (!string.IsNullOrEmpty(seg.ConflictGroup))
        {
            sb.AppendLine($"<color=#808080>互斥组: {seg.ConflictGroup}</color>");
        }

        return sb.ToString();
    }


    private void AppendArcanaStats(StringBuilder sb, Arcana a, int lv)
    {
        sb.AppendLine($"<color=#FF4500>伤害:</color> {a.GetDamage(lv)}");
        sb.AppendLine($"<color=#00FFFF>冷却:</color> {a.GetCooldown(lv):F2}s");

        float dist = a.GetDistance(lv);
        if (dist > 0) sb.AppendLine($"<color=white>射程:</color> {dist:F1}");

        float speed = a.GetSpeed(lv);
        if (speed > 0) sb.AppendLine($"<color=white>弹速:</color> {speed:F1}");

        int count = a.GetUseCount(lv);
        if (count > 0 && count < 999) sb.AppendLine($"<color=white>PP:</color> {count}");

        int pierce = a.GetPierce(lv);
        if (pierce > 0) sb.AppendLine($"<color=white>穿透:</color> {pierce}");
        else if (pierce < 0) sb.AppendLine($"<color=#808080>穿透: 无法穿透</color>");

        if (a.spinning)
        {
            sb.AppendLine($"<color=#BA55D3>旋转速度:</color> {a.GetSpinSpeed(lv):F0}");
        }
        string mechDesc = a.GetMechanicDescription();
        if (!string.IsNullOrEmpty(mechDesc))
        {
            sb.AppendLine();
            sb.AppendLine("<color=#FFD700>[特性]</color>");
            sb.AppendLine(mechDesc);
        }
    }

    private void AppendModifierStats(StringBuilder sb, ISpellModifier mod, int lv)
    {
        // 检查是否有任何加成，如果有则加个标题
        bool hasStats = false;
        StringBuilder tempSb = new(); // 临时存，确定有内容再加标题

        // 辅助宏：检查并添加行
        void CheckAndAdd(string name, float val, bool isPercent = false, bool isScale = false)
        {
            // 对于Scale(倍率)，基准是1；对于Bonus(加成)，基准是0
            bool changed = isScale ? Mathf.Abs(val - 1f) > 0.01f : Mathf.Abs(val) > 0.01f;

            if (changed)
            {
                hasStats = true;
                string valStr = isPercent ? $"{val:P0}" : $"{val:F1}";
                // 正面效果绿色，负面效果红色
                string color = (val > (isScale ? 1 : 0)) ? "green" : "red";
                string prefix = (isScale ? "x" : (val > 0 ? "+" : "")); // 倍率前加x，加成前加+

                tempSb.AppendLine($"  {name}: <color={color}>{prefix}{valStr}</color>");
            }
        }

        // 整数版本
        void CheckAndAddInt(string name, int val)
        {
            if (val != 0)
            {
                hasStats = true;
                string color = val > 0 ? "green" : "red";
                tempSb.AppendLine($"  {name}: <color={color}>{(val > 0 ? "+" : "")}{val}</color>");
            }
        }

        // --- 开始检测各项属性 ---

        // 1. 倍率 (Scale)
        CheckAndAdd("伤害倍率", mod.DamageScale(lv), true, true);
        CheckAndAdd("冷却倍率", mod.CooldownScale(lv), true, true);
        CheckAndAdd("射程倍率", mod.DistanceScale(lv), true, true);
        CheckAndAdd("弹速倍率", mod.SpeedScale(lv), true, true);
        CheckAndAdd("穿透倍率", mod.PierceScale(lv), true, true);
        CheckAndAdd("数量倍率", mod.UseCountScale(lv), true, true);
        CheckAndAdd("转速倍率", mod.SpinSpeedScale(lv), true, true);

        // 2. 固定加成 (Bonus)
        CheckAndAddInt("穿透次数", mod.PierceBonus(lv));
        CheckAndAddInt("基础伤害", mod.DamageBonus(lv));
        CheckAndAddInt("发射数量", mod.UseCountBonus(lv));
        CheckAndAdd("基础射程", mod.DistanceBonus(lv));
        CheckAndAdd("基础弹速", mod.SpeedBonus(lv));
        CheckAndAdd("基础转速", mod.SpinSpeedBonus(lv));

        if (hasStats)
        {
            sb.AppendLine("<b><color=#D3D3D3>属性修正:</color></b>");
            sb.Append(tempSb.ToString());
        }
    }
}
