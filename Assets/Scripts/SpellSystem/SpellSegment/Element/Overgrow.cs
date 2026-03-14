using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Overgrow : GrassBase
    {
        private static Overgrow _instance = new();
        private Overgrow()
        {
            id = "maosheng";
            segmentName = "茂盛";
            elementScale *= 1.2f;
        }

        public static Overgrow Instance { get => _instance; }
    }
}
