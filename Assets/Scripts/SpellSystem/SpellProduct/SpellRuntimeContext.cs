using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class SpellRuntimeContext
    {
        public bool isReturning = false;
        public float radius = 0f;
        public bool phaseSet = false;
        public float initialPhase = 0f;
        public Vector3 satelliteOffset = Vector3.zero;
        public float surroundStartAt = 0f;
        public bool deactivated = false;
    }
}

