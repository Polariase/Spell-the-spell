using Player;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AssetManager : MonoBehaviour
{
    public static AssetManager Instance;
    public List<Sprite> sprites = new();
    public Dictionary<string, Sprite> spriteMap = new();
    public List<ScriptableObject> sos = new();
    public Dictionary<string, ScriptableObject> soMap = new();

    public Sprite GetSprite(string key)
    {
        if (spriteMap.ContainsKey(key))
        {
            return spriteMap[key];
        }
        else
            return null;
    }

    private void Awake()
    {
        if(Instance==null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        spriteMap.Clear();
        foreach (var sp in sprites)
        {
            spriteMap[sp.name] = sp;
        }
        soMap.Clear();
        foreach (var so in sos)
        {
            soMap[so.name] = so;
        }
    }
}
