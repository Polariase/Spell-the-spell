using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class MagicMissile : Arcana
    {
        private static MagicMissile _instance = new();
        private MagicMissile()
        {
            id = "modan";
            segmentName = "Ä§µ¯";
        }

        public static MagicMissile Instance { get => _instance; }
    }
}

