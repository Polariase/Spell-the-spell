using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Thunder : ElectricBase
    {
        private static Thunder _instance = new();

        private Thunder()
        {
            id = "leidian";
            segmentName = "À×µç";
            elementScale *= 1.2f;
        }

        public static Thunder Instance { get => _instance; }
    }
}
