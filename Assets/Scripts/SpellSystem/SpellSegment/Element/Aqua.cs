using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Aqua : WaterBase
    {
        private static Aqua _instance = new();
        private Aqua()
        {
            id = "shuiliu";
            segmentName = "Ë®Á÷";
        }
        public static Aqua Instance { get => _instance; }
    }
}

