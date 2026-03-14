using MyPool;
using TMPro;
using UnityEngine;

public enum PopupType
{
    WeakDamage,
    Damage,
    EffectiveDamage,
    PerfectChant,
    NormalChant,
    BadChant,
    AwfulChant,
    Crash,
    DemonUnbound,
    ExpGain
}

public struct PopupData
{
    public string format;
    public Color color;
    public float fontSize;
    public FontStyles fontStyle;
    public PopupType type;
}

public class PopupManager : MonoBehaviour
{
    public static PopupManager Instance { get; private set; }
    public TextPool pool;

    public static readonly PopupData WEAK_DAMAGE_POPUP = new()
    {
        format = "{0}-",
        color = Color.white,
        fontSize = 10f,
        fontStyle = FontStyles.Normal,
        type = PopupType.WeakDamage
    };

    public static readonly PopupData DAMAGE_POPUP = new()
    {
        format = "{0}!",
        color = Color.white,
        fontSize = 10f,
        fontStyle = FontStyles.Normal,
        type = PopupType.Damage
    };

    public static readonly PopupData EFFECTIVE_DAMAGE_POPUP = new()
    {
        format = "{0}!!",
        color = new(1f, 0.84f, 0f, 1f),
        fontSize = 10f,
        fontStyle = FontStyles.Underline,
        type = PopupType.EffectiveDamage
    };

    public static readonly PopupData CRASH_POPUP = new()
    {
        format = "Crashed!",
        color = new(0.7f, 0.7f, 0.7f, 1f),
        fontSize = 10f,
        fontStyle = FontStyles.Normal,
        type = PopupType.Crash
    };

    public static readonly PopupData PERFECT_CHANT = new()
    {
        format = "Perfect",
        color = new(0.25f, 1f, 0.24f, 1f),
        fontSize = 16f,
        fontStyle = FontStyles.Normal,
        type = PopupType.PerfectChant
    };

    public static readonly PopupData NORMAL_CHANT = new()
    {
        format = "Not Bad",
        color = new(0.5f, 1f, 1f, 1f),
        fontSize = 16f,
        fontStyle = FontStyles.Normal,
        type = PopupType.NormalChant
    };

    public static readonly PopupData BAD_CHANT = new()
    {
        format = "Bad",
        color = new(1f, 0.63f, 0.22f, 1f),
        fontSize = 16f,
        fontStyle = FontStyles.Normal,
        type = PopupType.BadChant
    };

    public static readonly PopupData AWFUL_CHANT = new()
    {
        format = "Awful",
        color = new(1f, 0.18f, 0f, 1f),
        fontSize = 16f,
        fontStyle = FontStyles.Normal,
        type = PopupType.AwfulChant
    };

    public static readonly PopupData DEMON_UNBOUND = new()
    {
        format = "Unbound!!",
        color = new(0.54f, 0.01f, 0.01f, 1f),
        fontSize = 16f,
        fontStyle = FontStyles.Italic,
        type = PopupType.DemonUnbound
    };

    public static readonly PopupData EXP_POPUP = new()
    {
        format = "+{0} XP",
        color = new Color(1f, 0.95f, 0.4f, 1f),
        fontSize = 14f,
        fontStyle = FontStyles.Normal,
        type = PopupType.ExpGain
    };

    public void CreateDamagePopup(PopupData data, int num, Vector3 pos)
    {
        GameObject popupObj = pool.Get("Popup");
        Popup popup = popupObj.GetComponent<Popup>();

        float randomOffsetX = Random.Range(-0.7f, 0.7f);
        float randomOffsetY = Random.Range(-0.4f, 1f);
        pos += new Vector3(randomOffsetX, randomOffsetY, 0f);
        popup.Init(data, num, pos);
    }

    public void CreateChantPopup(PopupData data, Vector3 pos)
    {
        GameObject popupObj = pool.Get("Popup");
        Popup popup = popupObj.GetComponent<Popup>();
        float randomOffsetX = Random.Range(-0.7f, 0.7f);
        float randomOffsetY = Random.Range(-0.7f, 0.7f);
        pos += new Vector3(randomOffsetX, randomOffsetY, 0f);
        popup.Init(data, pos);
    }

    public void CreateCrashPopup(Vector3 pos)
    {
        GameObject popupObj = pool.Get("Popup");
        Popup popup = popupObj.GetComponent<Popup>();
        float randomOffsetX = Random.Range(-0.3f, 0.3f);
        float randomOffsetY = Random.Range(-0.3f, 0.3f);
        pos += new Vector3(randomOffsetX, randomOffsetY, 0f);
        popup.Init(CRASH_POPUP, pos);
    }

    public void CreateUnboundPopup(Vector3 pos)
    {
        GameObject popupObj = pool.Get("Popup");
        Popup popup = popupObj.GetComponent<Popup>();
        float randomOffsetX = Random.Range(-0.3f, 0.3f);
        float randomOffsetY = Random.Range(1f, 1.5f);
        pos += new Vector3(randomOffsetX, randomOffsetY, 0f);
        popup.Init(DEMON_UNBOUND, pos);
    }

    public void CreateExpPopup(int exp, Vector3 pos)
    {
        GameObject popupObj = pool.Get("Popup");
        Popup popup = popupObj.GetComponent<Popup>();
        float randomOffsetX = Random.Range(-0.2f, 0.2f);
        pos += new Vector3(randomOffsetX, 1.5f, 0f);

        popup.Init(EXP_POPUP, exp, pos);
    }

    public void Release(GameObject gameObject)
    {
        pool.Release(gameObject, "Popup");
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        pool = PoolManager.Instance.text;
    }
}
