using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SpellSystem
{
    public class Hollow : Error
    {
        private static Hollow _instance = new();
        private Hollow()
        {
            id = "xukong";
            segmentName = "Ðé¿Õ";
        }
        public static Hollow Instance { get => _instance; }
    }
}

