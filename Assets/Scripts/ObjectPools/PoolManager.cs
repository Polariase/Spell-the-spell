using MyPool;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance;
    public TextPool text;
    public SpellProductPool product;
    public EntityPool entity;

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            text = GetComponentInChildren<TextPool>();
            product = GetComponentInChildren<SpellProductPool>();
            entity = GetComponentInChildren<EntityPool>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void DeactiveAll()
    {
        text.DeactivateAllPoolObjects();
        product.DeactivateAllPoolObjects();
    }
}
