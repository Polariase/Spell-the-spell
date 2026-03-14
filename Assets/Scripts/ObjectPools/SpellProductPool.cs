using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace MyPool
{
    public class SpellProductPool : MyObjectPool
    {
        protected override ObjectPool<GameObject> CreatePool(GameObject _obj)
        {
            return new(
                    /*createFunc:*/ () => Instantiate(_obj, transform),
                    /*actionOnGet:*/ (obj) => { if (obj == null) Debug.LogWarning("Get Null From Pool"); },
                    /*actionOnRelease:*/ (obj) => { if (obj != null) obj.SetActive(false); else Debug.LogWarning("Free Null From Pool"); },
                    /*actionOnDestroy*:*/ (obj) => { if (obj != null) Destroy(obj); },
                    /*collectionCheck:*/ true,
                    /*defaultCapacity:*/ 10,
                    /*maxSize:*/ 200);
        }
    }
}

