using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace MyPool
{
    public class TextPool : MyObjectPool
    {
        protected override ObjectPool<GameObject> CreatePool(GameObject _obj)
        {
            return new(
                    /*createFunc:*/ () => Instantiate(_obj, transform),
                    /*actionOnGet:*/ (obj) => { if (obj != null) obj.SetActive(true); else Debug.LogWarning("Get Null From Pool"); },
                    /*actionOnRelease:*/ (obj) =>
                                         {
                                             if (obj != null)
                                             {
                                                 obj.SetActive(false);
                                                 obj.transform.SetParent(transform);
                                                 obj.layer = LayerMask.NameToLayer("UI");
                                             }
                                             else Debug.LogWarning("Free Null From Pool");
                                         },
                    /*actionOnDestroy*:*/ (obj) => { if (obj != null) Destroy(obj); },
                    /*collectionCheck:*/ true,
                    /*defaultCapacity:*/ 10,
                    /*maxSize:*/ 200);
        }
    }
}

