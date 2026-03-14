using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    interface ISpellModifier
    {
        int DefaultPriority => 20;
        int PierceBonus(int lv)
        {
            return 0;
        }
        int DamageBonus(int lv)
        {
            return 0;
        }
        float SpeedBonus(int lv)
        {
            return 0f;
        }
        float DistanceBonus(int lv)
        {
            return 0f;
        }
        int UseCountBonus(int lv)
        {
            return 0;
        }

        float SpinSpeedBonus(int lv)
        {
            return 0f;
        }
        float DamageScale(int lv)
        {
            return 1f;
        }
        float SpeedScale(int lv)
        {
            return 1f;
        }
        float DistanceScale(int lv)
        {
            return 1f;
        }
        float SpinSpeedScale(int lv)
        {
            return 1f;
        }
        float PierceScale(int lv)
        {
            return 1f;
        }
        float UseCountScale(int lv)
        {
            return 1f;
        }
        float CooldownScale(int lv)
        {
            return 1f;
        }

        float ElementScale(Spell spell, int lv)
        {
            return 1f;
        }

        int GetPriority(int value)
        {
            return DefaultPriority;
        }

        void ModifySpell(Spell spell, int lv)
        {
            spell.damage += DamageBonus(lv);
            spell.damage = Mathf.RoundToInt(spell.damage * DamageScale(lv));

            spell.damage = Mathf.RoundToInt(spell.damage * ElementScale(spell, lv));

            spell.pierce += PierceBonus(lv);
            spell.pierce = Mathf.CeilToInt(spell.pierce * PierceScale(lv));

            spell.speed += SpeedBonus(lv);
            spell.speed *= SpeedScale(lv);
            if (spell.speed <= 0f) spell.speed = 0.1f;

            if (spell.spinning)
            {
                spell.spinSpeed += SpinSpeedBonus(lv);
                spell.spinSpeed *= SpinSpeedScale(lv);
            }

            spell.distance += DistanceBonus(lv);
            spell.distance *= DistanceScale(lv);

            spell.maxUseCount += UseCountBonus(lv);
            spell.maxUseCount = Mathf.RoundToInt(spell.maxUseCount * UseCountScale(lv));

            spell.cooldown *= CooldownScale(lv);
            if (spell.cooldown <= 0.05f) spell.cooldown = 0.05f;
        }
    }
}

