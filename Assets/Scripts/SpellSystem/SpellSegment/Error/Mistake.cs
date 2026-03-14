using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Mistake : Error
    {
        private static Mistake _instance = new();
        private Mistake()
        {
            id = "miuwu";
            segmentName = "ÃýÎó";
        }

        public static Mistake Instance { get => _instance; set => _instance = value; }
    }

}
