using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Conflict : Error
    {
        private static Conflict _instance = new();
        private Conflict()
        {
            id = "chongtu";
            segmentName = "³åÍ»";
        }

        public static Conflict Instance { get => _instance; set => _instance = value; }
    }
}

