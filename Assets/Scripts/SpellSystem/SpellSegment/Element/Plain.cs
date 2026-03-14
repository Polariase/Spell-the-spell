using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class Plain : Element
    {
        private static Plain _instance = new();
        private Plain()
        {
            id = "pingfan";
            segmentName = "Æ½·²";
        }

        public void DefaultElementModifier(Spell spell)
        {
            ((ISpellModifier)Instance).ModifySpell(spell, 0);
        }

        public static Plain Instance { get => _instance; }
    }
}

