using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewAvatar", menuName = "Game/Avatar Config")]
public class AvatarConfig : ScriptableObject
{
    [Header("唯一标识")]
    public string id;

    [Header("视觉信息")]
    public Sprite portrait;

    [Header("绑定数据")]
    public RaceType race;
}
