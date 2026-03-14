using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace SpellSystem
{
    public static class SpellParser
    {
        public static SpellSegment ParseSegment(string id)
        {
            if (SegmentMap.map.TryGetValue(id, out SpellSegment segment))
                return segment;
            return null;
        }

        public static Spell Compose(CharController caster, List<SpellSegment> list)
        {
            Arcana arcana = null;
            Trail predict = Straight.Instance;
            Action<SpellProduct> baseMoveLogic = Straight.Instance.MoveLogic;
            Action<SpellProduct> extraMoveLogic = null;
            Action<Spell> modifyLogic = null;
            Action<SpellProduct> paramSetter = null;
            Func<SpellProduct, bool> expireLogic = Straight.Instance.ExpireLogic;
            int segCount = 0;
            int cost = 0;
            bool hasTrail = false;
            bool hasModifier = false;
            bool hasElement = false;
            bool hasError = false;
            bool optimal = true;
            int priority = 0;
            string spellName = "";
            foreach (SpellSegment item in list)
            {
                int lv = GetLevel(caster, item);
                if (lv < 0) continue;
                spellName = spellName.Insert(0, item.segmentName);
                ++segCount;
                cost += item.GetCost(lv);
                switch (item.segmentType)
                {
                    case SegmentType.Arcana:
                        arcana = item as Arcana;
                        break;
                    case SegmentType.Trail:
                        if (item is Trail trailItem)
                        {
                            predict = trailItem;
                            if (trailItem.absolute)
                            {
                                baseMoveLogic = trailItem.MoveLogic;
                                expireLogic = trailItem.ExpireLogic;
                            }
                            else
                            {
                                extraMoveLogic += trailItem.MoveLogic;
                            }
                            hasTrail = true;
                        }
                        break;
                    case SegmentType.Modifier:
                        {
                            hasModifier = true;
                        }
                        break;
                    case SegmentType.Element:
                        {
                            hasElement = true;
                        }
                        break;
                    case SegmentType.Error:
                        {
                            hasError = true;
                        }
                        break;
                    default:
                        break;
                }
                if (item is ISpellModifier modifier)
                {
                    modifyLogic += s => modifier.ModifySpell(s, lv);
                    if (optimal)
                    {
                        optimal = priority <= modifier.GetPriority(priority);
                        priority = modifier.GetPriority(priority);
                    }
                }
                if (item is IParamSetter setter)
                {
                    paramSetter += setter.SetParam;
                }
            }
            if (arcana == null)
            {
                PopupManager.Instance.CreateChantPopup(PopupManager.AWFUL_CHANT, caster.transform.position);
                return null;
            }
            else
            {
                bool startWithArcana = list[0] == arcana;
                bool flawless = !hasError && hasModifier && hasElement && hasTrail;
                if (!hasElement)
                {
                    modifyLogic += Plain.Instance.DefaultElementModifier;
                    spellName = spellName.Insert(0, Plain.Instance.segmentName);
                }

                if (hasError)
                {
                    PopupManager.Instance.CreateChantPopup(PopupManager.BAD_CHANT, caster.transform.position);
                }
                else if (flawless && optimal && startWithArcana)
                {
                    PopupManager.Instance.CreateChantPopup(PopupManager.PERFECT_CHANT, caster.transform.position);
                    modifyLogic += Perfect.Instance.PerfectModifier;
                    spellName = spellName.Insert(0, Perfect.Instance.segmentName);
                }
                else
                {
                    PopupManager.Instance.CreateChantPopup(PopupManager.NORMAL_CHANT, caster.transform.position);
                }
                return BuildSpell(caster, spellName, segCount, cost, arcana, predict, baseMoveLogic, extraMoveLogic, modifyLogic, expireLogic, paramSetter);
            }
        }

        public static Spell TryCompose(CharController caster, List<SpellSegment> list)
        {
            Arcana arcana = null;
            Action<SpellProduct> baseMoveLogic = Straight.Instance.MoveLogic;
            Action<SpellProduct> extraMoveLogic = null;
            Action<Spell> modifyLogic = null;
            Action<SpellProduct> paramSetter = null;
            Func<SpellProduct, bool> expireLogic = Straight.Instance.ExpireLogic;
            int segCount = 0;
            int cost = 0;
            bool hasElement = false;
            foreach (SpellSegment item in list)
            {
                int lv = GetLevel(caster, item);
                if (lv < 0) continue;
                ++segCount;
                cost += item.GetCost(lv);
                switch (item.segmentType)
                {
                    case SegmentType.Arcana:
                        arcana = item as Arcana;
                        break;
                    case SegmentType.Trail:
                        if (item is Trail trailItem)
                        {
                            if (trailItem.absolute)
                            {
                                baseMoveLogic = trailItem.MoveLogic;
                                expireLogic = trailItem.ExpireLogic;
                            }
                            else
                            {
                                extraMoveLogic += trailItem.MoveLogic;
                            }
                        }
                        break;
                    case SegmentType.Element:
                        {
                            hasElement = true;
                        }
                        break;
                    default:
                        break;
                }
                if (item is ISpellModifier modifier)
                {
                    modifyLogic += s => modifier.ModifySpell(s, lv);
                }
                if (item is IParamSetter setter)
                {
                    paramSetter += setter.SetParam;
                }
            }
            if(!hasElement)
            {
                modifyLogic += Plain.Instance.DefaultElementModifier;
            }
            return BuildSpell(caster, "TestSpell", segCount, cost, arcana, null, baseMoveLogic, extraMoveLogic, modifyLogic, expireLogic, paramSetter);
        }

        public static Spell BuildSpell(CharController caster, string name, int segCount, int cost, Arcana arcana, Trail predict, Action<SpellProduct> baseMoveLogic, Action<SpellProduct> extraMoveLogic, Action<Spell> modifyLogic, Func<SpellProduct, bool> expireLogic, Action<SpellProduct> paramSetter)
        {
            int lv = caster.knownArcana[arcana];
            Spell spell = new()
            {
                caster = caster,
                spellName = name,
                segmentCount = segCount,
                mpCost = cost,
                predictor = predict,
                distance = arcana.GetDistance(lv),
                speed = arcana.GetSpeed(lv),
                pierce = arcana.GetPierce(lv),
                damage = arcana.GetDamage(lv),
                arcanaId = arcana.id,
                spinning = arcana.spinning,
                spinSpeed = arcana.GetSpinSpeed(lv),
                BaseMoveLogic = baseMoveLogic,
                ExpireLogic = expireLogic,
                ExtraMoveLogic = extraMoveLogic,
                SetParam = paramSetter,
                AttackLogic = arcana.AttackLogic,
                ReleaseLogic = arcana.ReleaseLogic,
                maxUseCount = arcana.GetUseCount(lv),
                cooldown = arcana.GetCooldown(lv)
            };
            modifyLogic?.Invoke(spell);
            spell.useCount = spell.maxUseCount;
            spell.timer = new CooldownTimer(spell.cooldown);
            spell.pool = PoolManager.Instance.product;
            return spell;
        }

        public static int GetLevel(CharController caster, SpellSegment segment)
        {
            if (segment == null) return -1;

            if (segment is Error) return 0;
            if (segment is Arcana a && caster.knownArcana.TryGetValue(a, out int l1)) return l1;
            if (segment is Trail t && caster.knownTrail.TryGetValue(t, out int l2)) return l2;
            if (segment is Modifier m && caster.knownModifier.TryGetValue(m, out int l3)) return l3;
            if (segment is Element e && caster.knownElement.TryGetValue(e, out int l4)) return l4;

            return -1;
        }
    }
}


