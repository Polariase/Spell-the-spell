using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Blaze : FireBase
    {
        private static Blaze _instance = new();
        private Blaze()
        {
            id = "menghuo";
            segmentName = "ÃÍ»ğ";
            elementScale *= 1.2f;
        }

        public static Blaze Instance { get => _instance; }
    }
}

