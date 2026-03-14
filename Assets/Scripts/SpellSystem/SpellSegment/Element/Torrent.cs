using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
public class Torrent : WaterBase
{
        private static Torrent _instance = new();
        private Torrent() : base()
        {
            id = "jiliu";
            segmentName = "¼¤Á÷";
            elementScale *= 1.2f;
        }

        public static Torrent Instance { get => _instance; }
    }
}

