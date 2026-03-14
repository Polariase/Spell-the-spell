using UnityEngine;
using BehaviorDesigner.Runtime;
using SpellSystem;

[System.Serializable]
public class SharedSpell : SharedVariable<Spell>
{
    public static implicit operator SharedSpell(Spell value) { return new SharedSpell { Value = value }; }
}