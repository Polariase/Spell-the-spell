using System.Collections;
using System.Collections.Generic;
using System.IO.Pipes;
using UnityEngine;

namespace SpellSystem
{
    public class Ember : FireBase
    {
        private static Ember _instance = new();
        private Ember()
        {
            id = "huohua";
            segmentName = "»ğ»¨";
        }
        public static Ember Instance { get => _instance; }
    }
}

