using SpellSystem;
using SpellSystem.SpellSystem;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Rendering;

public class SegmentMap
{
    public static Dictionary<string, SpellSegment> map = new()
    {
        {Duplicate.Instance.id, Duplicate.Instance },
        {MagicMissile.Instance.id, MagicMissile.Instance },
        {Straight.Instance.id, Straight.Instance },
        {Boomerang.Instance.id, Boomerang.Instance },
        {MagicShield.Instance.id,MagicShield.Instance },
        {MagicScythe.Instance.id,MagicScythe.Instance },
        {MagicAxe.Instance.id,MagicAxe.Instance },
        {Teleport.Instance.id,Teleport.Instance },
        {FullMoon.Instance.id, FullMoon.Instance },
        {Returning.Instance.id, Returning.Instance },
        {Piercing.Instance.id, Piercing.Instance },
        {MagicArrow.Instance.id, MagicArrow.Instance },
        {MagicTrident.Instance.id,MagicTrident.Instance },
        {Snake.Instance.id, Snake.Instance },
        {Mistake.Instance.id,Mistake.Instance },
        {Conflict.Instance.id,Conflict.Instance },
        {Plain.Instance.id,Plain.Instance },
        {Ember.Instance.id,Ember.Instance },
        {Blaze.Instance.id,Blaze.Instance },
        {Aqua.Instance.id,Aqua.Instance },
        {Torrent.Instance.id,Torrent.Instance },
        {Grassy.Instance.id,Grassy.Instance },
        {Overgrow.Instance.id,Overgrow.Instance },
        {Spark.Instance.id,Spark.Instance },
        {Thunder.Instance.id,Thunder.Instance },
        {DragonBreath.Instance.id,DragonBreath.Instance },
        {Outrage.Instance.id,Outrage.Instance },
        {Hollow.Instance.id,Hollow.Instance },
        {Satellite.Instance.id,Satellite.Instance },
        {Surrounding.Instance.id,Surrounding.Instance },
        {Perfect.Instance.id,Perfect.Instance }
    };

    public static SpellSegment Get(string id)
    {
        if (!map.ContainsKey(id))
            return null;
        else
            return map[id];
    }

}
