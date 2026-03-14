using SpellSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpellSystem
{
    [Serializable]
    public class CharData
    {
        [Header("基本身份")]
        public string id;
        public string characterName;
        public bool isPlayer;       

        [Header("天生属性")]
        public AvatarConfig avatarConfig;
        public NatureType natureType;
        public ElementType majorElementType;

        [Header("AI 配置")]
        public float aiDifficulty = 1.0f; // 1.0 ~ 1.5，玩家此项无视

        [Header("初始技能包")]
        // 存储初始会的法术片段 ID (字符串)，在初始化时从 SegmentMap 读取
        public List<string> initialSegmentIDs = new();
    }

    [Serializable]
    public class SpellSegmentData
    {
        public string segmentID;
        public int level;
        public SpellSegmentData(string id, int lv)
        {
            segmentID = id;
            level = lv;
        }
    }
}
