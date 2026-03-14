using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SpellSystem
{
    public class Spark : ElectricBase
    {
        private static Spark _instance = new();

        private Spark()
        {
            id = "dianguang";
            segmentName = "ต็นโ";
        }

        public static Spark Instance { get => _instance; }
    }
}
