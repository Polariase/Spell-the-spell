using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Entry : MonoBehaviour
{
    public TextMeshProUGUI segText;
    public TextMeshProUGUI lvText;

    private void Awake()
    {
        segText = transform.Find("Seg").GetComponent<TextMeshProUGUI>();
        lvText = transform.Find("Lv").GetComponent<TextMeshProUGUI>();
    }

    public void SetEntry(SpellSegment seg, int lv)
    {
        string typeStr = seg.segmentType switch
        {
            SegmentType.Arcana => "(ÃØ)",
            SegmentType.Element => "(Ôª)",
            SegmentType.Trail => "(¹ì)",
            SegmentType.Modifier => "(ÐÞ)",
            _ => "(?)"
        };
        segText.SetText(typeStr + " " + seg.segmentName);
        lvText.SetText("lv{0}", lv);
    }
}
