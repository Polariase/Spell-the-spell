using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SpellSystem
{
    public class Straight : Trail
    {
        private static Straight _instance = new();
        private Straight()
        {
            id = "xianxing";
            segmentName = "Япад";
            cost = 0;
            absolute = true;
            educable = 0;
        }

        public override void MoveLogic(SpellProduct sp)
        {
            sp.virtualPos += Time.fixedDeltaTime * sp.speed * sp.virtualDir;
        }

        public static Straight Instance { get => _instance; }
    }
}

