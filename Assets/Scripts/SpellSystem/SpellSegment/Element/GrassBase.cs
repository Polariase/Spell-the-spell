using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    public class GrassBase : Element
    {
        protected GrassBase()
        {
            elementType = ElementType.Grass;
            elementScale = 1f;
        }
    }
}

