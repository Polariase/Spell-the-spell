using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class DragonBreath : DragonBase
    {
        private static DragonBreath _instance = new();
        private DragonBreath()
        {
            id = "longxi";
            segmentName = "ÁúÏ¢";
        }
        public static DragonBreath Instance { get => _instance; }
    }
}
