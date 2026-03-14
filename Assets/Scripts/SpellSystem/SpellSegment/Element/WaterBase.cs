using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class WaterBase : Element
    {
        protected WaterBase()
        {
            elementType = ElementType.Water;
            elementScale = 1f;
        }
    }
}
