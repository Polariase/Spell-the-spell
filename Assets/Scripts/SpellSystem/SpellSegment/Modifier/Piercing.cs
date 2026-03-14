using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SpellSystem
{
    public class Piercing : Modifier
    {
        private static Piercing _instance = new();
        private Piercing()
        {
            id = "chuanci";
            segmentName = "´©´Ì";
        }

        public override int DefaultPriority => 10;

        public override int PierceBonus(int lv)
        {
            return 1 + lv / 2;
        }

        public static Piercing Instance { get => _instance; }
    }
}

