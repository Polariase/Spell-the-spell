using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class DragonBase : Element
    {
        protected DragonBase()
        {
            elementType = ElementType.Dragon;
            elementScale = 1.25f;
            educable = 0;
        }
    }
}

