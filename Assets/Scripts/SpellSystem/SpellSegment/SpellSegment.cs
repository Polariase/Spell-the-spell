using UnityEngine;


namespace SpellSystem
{
    public enum SegmentType
    {
        Error,
        Arcana,
        Trail,
        Modifier,
        Element
    }

    public class SpellSegment
    {
        public string id;
        public string segmentName;
        public SegmentType segmentType;
        protected int cost = 30;
        public int maxLevel = 5;
        public int educable = 1;//0 not educable, 1 all educable, 2 only player educable
        public int BaseExpCost => 100;

        public int ExpCostAtLevel(int lv)
        {
            return Mathf.RoundToInt(BaseExpCost * Mathf.Pow(1.5f, lv));
        }

        public virtual string ConflictGroup => null;
        protected virtual float CostGrowth => 0.1f;

        public int GetCost(int lv)
        {
            return Mathf.RoundToInt(cost * (1f + (lv - 1) * CostGrowth));
        }

        public string SegmentTypeString() => segmentType switch
        {
            SegmentType.Arcana => "Arcana",
            SegmentType.Trail => "Trail",
            SegmentType.Modifier => "Modifier",
            SegmentType.Error => "Error",
            SegmentType.Element => "Element",
            _ => "Unknown"
        };

        public string SegmentTypeName() => segmentType switch
        {
            SegmentType.Arcana => "ÃØÊõ",
            SegmentType.Trail => "¹ì¼£",
            SegmentType.Modifier => "ÐÞÊÎ",
            SegmentType.Error => "´íÎó",
            SegmentType.Element => "ÔªËØ",
            _ => "Î´Öª"
        };
    }
}