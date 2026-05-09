using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PickupLog : MonoBehaviour
{
    public static PickupLog Instance { get; private set; }
    public TMP_FontAsset font;
    public Sprite goldIcon;

    const int   MaxEntries  = 6;
    const float EntryHeight = 42f;
    const float EntryGap    = 6f;
    const float BaseY       = 80f;
    const float BaseX       = -20f;
    const float EntryWidth  = 300f;
    const float DisplayTime = 3f;
    const float FadeTime    = 0.5f;

    Transform _canvasT;
    readonly List<GameObject> _entries = new List<GameObject>();

    public static readonly Color ColGold = new Color(0.95f, 0.78f, 0.2f);

    void Awake()
    {
        Instance = this;
        _canvasT = transform.parent;
    }

    public static void Add(string text, Color color, Sprite icon = null)
    {
        Instance?.Log(text, color, icon);
    }

    public void Log(string text, Color color, Sprite icon = null)
    {
        // Remove oldest if full
        if (_entries.Count >= MaxEntries)
        {
            var oldest = _entries[0];
            _entries.RemoveAt(0);
            if (oldest != null) Destroy(oldest);
        }

        // Shift existing entries up
        foreach (var e in _entries)
        {
            if (e == null) continue;
            var r = e.GetComponent<RectTransform>();
            if (r != null) r.anchoredPosition += new Vector2(0f, EntryHeight + EntryGap);
        }

        var entry = MakeEntry(text, color, icon);
        _entries.Add(entry);
        StartCoroutine(FadeEntry(entry));
    }

    GameObject MakeEntry(string text, Color color, Sprite icon)
    {
        var row = new GameObject("LogEntry");
        row.transform.SetParent(_canvasT, false);
        var rowRt = row.AddComponent<RectTransform>();
        rowRt.anchorMin        = new Vector2(1f, 0f);
        rowRt.anchorMax        = new Vector2(1f, 0f);
        rowRt.pivot            = new Vector2(1f, 0f);
        rowRt.anchoredPosition = new Vector2(BaseX, BaseY);
        rowRt.sizeDelta        = new Vector2(EntryWidth, EntryHeight);

        row.AddComponent<Image>().color = new Color(0.05f, 0.04f, 0.02f, 0.82f);

        // Gold border line on the left
        var bar = new GameObject("Bar");
        bar.transform.SetParent(row.transform, false);
        bar.AddComponent<Image>().color = ColGold;
        var bRt = bar.GetComponent<RectTransform>();
        bRt.anchorMin = new Vector2(0f, 0f);
        bRt.anchorMax = new Vector2(0f, 1f);
        bRt.pivot     = new Vector2(0f, 0.5f);
        bRt.offsetMin = Vector2.zero;
        bRt.offsetMax = new Vector2(3f, 0f);

        bool hasIcon = icon != null;
        if (hasIcon)
        {
            var iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(row.transform, false);
            var img = iconGo.AddComponent<Image>();
            img.sprite         = icon;
            img.preserveAspect = true;
            img.raycastTarget  = false;
            var iRt = img.GetComponent<RectTransform>();
            iRt.anchorMin        = new Vector2(0f, 0.5f);
            iRt.anchorMax        = new Vector2(0f, 0.5f);
            iRt.pivot            = new Vector2(0f, 0.5f);
            iRt.anchoredPosition = new Vector2(10f, 0f);
            iRt.sizeDelta        = new Vector2(24f, 24f);
        }

        var txtGo = new GameObject("Label");
        txtGo.transform.SetParent(row.transform, false);
        var tmp = txtGo.AddComponent<TextMeshProUGUI>();
        tmp.text          = text;
        tmp.fontSize      = 18;
        tmp.fontStyle     = FontStyles.Bold;
        tmp.color         = color;
        tmp.alignment     = TextAlignmentOptions.Right;
        tmp.raycastTarget = false;
        if (font != null) tmp.font = font;
        var tRt = tmp.GetComponent<RectTransform>();
        tRt.anchorMin = Vector2.zero;
        tRt.anchorMax = Vector2.one;
        tRt.offsetMin = new Vector2(hasIcon ? 40f : 10f, 0f);
        tRt.offsetMax = new Vector2(-10f, 0f);

        return row;
    }

    IEnumerator FadeEntry(GameObject entry)
    {
        yield return new WaitForSecondsRealtime(DisplayTime);
        if (entry == null) { _entries.Remove(null); yield break; }

        var cg    = entry.AddComponent<CanvasGroup>();
        float elapsed = 0f;
        while (elapsed < FadeTime && entry != null)
        {
            elapsed  += Time.unscaledDeltaTime;
            cg.alpha  = Mathf.Lerp(1f, 0f, elapsed / FadeTime);
            yield return null;
        }

        _entries.Remove(entry);
        if (entry != null) Destroy(entry);
    }
}
