using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Duplicate : Error
    {
        private static Duplicate _instance = new();
        private Duplicate()
        {
            id = "chongfu";
            segmentName = "ÖØ¸´";
        }

        public static Duplicate Instance { get => _instance; set => _instance = value; }
    }

}
