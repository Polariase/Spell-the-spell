using SpellSystem;
using System;
using System.Diagnostics;

public static class EnumExtensions
{
    public static string ToChinese(this NatureType nature)
    {
        return nature switch
        {
            NatureType.Hardy => "ÇÚ·Ü",
            NatureType.Brave => "ÓÂ¸Ò",
            NatureType.Timid => "µ¨Ð¡",
            NatureType.Hasty => "¼±Ôê",
            NatureType.Calm => "Àä¾²",
            NatureType.Careful => "É÷ÖØ",
            _ => "×½Ãþ²»Í¸"
        };
    }

    public static string ToChinese(this ElementType element)
    {
        return element switch
        {
            ElementType.Fire => "»ð",
            ElementType.Water => "Ë®",
            ElementType.Grass => "²Ý",
            ElementType.Electric => "µç",
            ElementType.Dragon => "Áú",
            _ => "Ò»°ã"
        };
    }

    public static string ToChinese(this RaceType race)
    {
        return race switch
        {
            RaceType.Human => "ÈËÀà",
            RaceType.Fairy => "¾«Áé",
            RaceType.Demon => "¶ñÄ§",
            _ => "???"
        };
    }

    public static NatureType ParseNature(string cnStr)
    {
        foreach (NatureType type in Enum.GetValues(typeof(NatureType)))
        {
            if (type.ToChinese() == cnStr) return type;
        }
        return NatureType.Hardy;
    }

    public static ElementType ParseElement(string cnStr)
    {
        foreach (ElementType type in Enum.GetValues(typeof(ElementType)))
        {
            if (type.ToChinese() == cnStr) return type;
        }
        return ElementType.Fire;
    }

    public static RaceType ParseRace(string cnStr)
    {
        foreach (RaceType type in Enum.GetValues(typeof(RaceType)))
        {
            if (type.ToChinese() == cnStr) return type;
        }
        return RaceType.Human;
    }
}