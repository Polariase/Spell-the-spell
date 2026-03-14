using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class MagicArrow : Arcana
    {
        private static MagicArrow _instance = new();

        private MagicArrow()
        {
            id = "mojian";
            segmentName = "Ä§¼ı";
            distance = 22f;
            speed = 25f;
            damage = 8;
            cooldown = 0.25f;
            spinning = false;
        }

        public static MagicArrow Instance { get => _instance; }
    }
}

