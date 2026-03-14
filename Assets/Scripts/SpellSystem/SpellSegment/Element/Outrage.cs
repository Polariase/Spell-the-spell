using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Outrage : DragonBase
    {
        private static Outrage _instance = new();

        private Outrage()
        {
            id = "nilinzhinu";
            segmentName = "ÄæÁÛÖ®Å­";
            elementScale *= 1.2f;
        }

        public static Outrage Instance { get => _instance; }
    }
}