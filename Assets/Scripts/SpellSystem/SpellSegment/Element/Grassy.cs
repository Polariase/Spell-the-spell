using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
public class Grassy : GrassBase
{
        private static Grassy _instance = new();
        private Grassy()
        {
            id = "feiye";
            segmentName = "·ÉÒ¶";
        }
        public static Grassy Instance { get => _instance; }
    }

}
