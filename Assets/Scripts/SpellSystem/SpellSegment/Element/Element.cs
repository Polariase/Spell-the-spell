using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SpellSystem
{
    public enum ElementType
    {
        Normal,
        Fire,
        Water,
        Grass,
        Electric,
        Dragon
    }

    public static class ElementManager
    {
        public static readonly Color Fire = new(0.86f, 0.08f, 0.24f, 1f);
        public static readonly Color Water = new(0.12f, 0.56f, 1f, 1f);
        public static readonly Color Grass = new(0.31f, 0.78f, 0.47f, 1f);
        public static readonly Color Electric = new(1f, 0.75f, 0f, 1f);
        public static readonly Color Dragon = new(0.54f, 0.17f, 0.89f, 1f);
        public static readonly Color Purple = new(0.5f, 0f, 0.5f, 1f);


        public static readonly float[,] typeChart =
        {
        //               N       F        W        G        E        D
        /* Normal 0*/ { 1f,     1f,      1f,      1f,      1f,      1f   },
        /* Fire   1*/ { 1f,     0.75f,   0.75f,   1.33f,   1f,      0.75f },
        /* Water  2*/ { 1f,     1.33f,   0.75f,   0.75f,   1f,      0.75f },
        /* Grass  3*/ { 1f,     0.75f,   1.33f,   0.75f,   1f,      0.75f },
        /* Elec   4*/ { 1f,     1f,      1.33f,   0.75f,   0.75f,   0.75f },
        /* Drag   5*/ { 1f,     1f,      1f,      1f,      1f,      1.33f }
        };

        public static Color GetColor(ElementType type)
        {
            return type switch
            {
                ElementType.Normal => Color.white,
                ElementType.Fire => Fire,
                ElementType.Water => Water,
                ElementType.Grass => Grass,
                ElementType.Electric => Electric,
                ElementType.Dragon => Dragon,
                _ => Color.white
            };
        }

        public static float TypeScale(ElementType attackType, ElementType targetType)
        {
            return typeChart[(int)attackType, (int)targetType];
        }

        public static int TypeScale(int damage, ElementType attackType, ElementType targetType)
        {
            return Mathf.RoundToInt(damage * typeChart[(int)attackType, (int)targetType]);
        }
    }

    public class Element : SpellSegment, ISpellModifier
    {
        public ElementType elementType;

        public float elementScale = 0.7f;

        protected Element()
        {
            segmentType = SegmentType.Element;
            elementType = ElementType.Normal;
            maxLevel = 0;
        }

        public override string ConflictGroup => "Element";

        int ISpellModifier.DefaultPriority => 20;

        public float ElementScale(Spell spell, int lv)
        {
            spell.elementType = elementType;
            float skilled = spell.elementType == spell.caster.majorType ? 1.1f : 1f;
            return elementScale * skilled;
        }
    }
}
