using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelUI : MonoBehaviour
{
    public static LevelUI Instance { get; private set; }
    public TMP_FontAsset font;

    TMP_Text _levelText;
    Image    _xpFill;
    TMP_Text _xpText;
    TMP_Text _levelUpText;

    static readonly Color ColGold   = new Color(0.95f, 0.78f, 0.2f);
    static readonly Color ColBorder = new Color(0.8f,  0.65f, 0.1f, 1f);
    static readonly Color ColBg     = new Color(0.08f, 0.06f, 0.04f, 0.92f);
    static readonly Color ColXPBar  = new Color(0.25f, 0.6f,  1f,   1f);
    static readonly Color ColXPBg   = new Color(0.12f, 0.12f, 0.12f, 1f);

    void Awake()
    {
        Instance = this;
        BuildUI();
        PlayerLevel.OnLevelUp += HandleLevelUp;
    }

    void OnDestroy() { PlayerLevel.OnLevelUp -= HandleLevelUp; }

    void BuildUI()
    {
        var canvasT = transform.parent;

        // ── Badge panel ──────────────────────────────────────────────
        var panel = new GameObject("LevelPanel");
        panel.transform.SetParent(canvasT, false);
        panel.AddComponent<Image>().color = ColBg;
        var rt = panel.GetComponent<RectTransform>();
        rt.anchorMin        = new Vector2(0f, 0f);
        rt.anchorMax        = new Vector2(0f, 0f);
        rt.pivot            = new Vector2(0f, 0f);
        rt.anchoredPosition = new Vector2(20f, 20f);
        rt.sizeDelta        = new Vector2(320f, 84f);

        // borders
        AddBorder(panel.transform, new Vector2(0,1), new Vector2(1,1), new Vector2(0,-2), Vector2.zero);
        AddBorder(panel.transform, new Vector2(0,0), new Vector2(1,0), new Vector2(0, 2), Vector2.zero);
        AddBorder(panel.transform, new Vector2(0,0), new Vector2(0,1), new Vector2(2, 0), Vector2.zero);
        AddBorder(panel.transform, new Vector2(1,0), new Vector2(1,1), new Vector2(2, 0), new Vector2(-2,0));

        // "LV 1" label
        _levelText = AddText("LvTxt", panel.transform, 30, true, ColGold);
        _levelText.text = "LV  1";
        var lRt = _levelText.GetComponent<RectTransform>();
        lRt.anchorMin        = new Vector2(0f, 1f);
        lRt.anchorMax        = new Vector2(1f, 1f);
        lRt.pivot            = new Vector2(0f, 1f);
        lRt.anchoredPosition = new Vector2(10f, -5f);
        lRt.sizeDelta        = new Vector2(-10f, 26f);

        // XP bar track
        var track = new GameObject("XPTrack");
        track.transform.SetParent(panel.transform, false);
        track.AddComponent<Image>().color = ColXPBg;
        var trRt = track.GetComponent<RectTransform>();
        trRt.anchorMin        = new Vector2(0f, 0f);
        trRt.anchorMax        = new Vector2(1f, 0f);
        trRt.pivot            = new Vector2(0f, 0f);
        trRt.anchoredPosition = new Vector2(8f, 18f);
        trRt.sizeDelta        = new Vector2(-16f, 16f);

        // XP fill — uses anchorMax.x to represent progress
        var fillGo = new GameObject("XPFill");
        fillGo.transform.SetParent(track.transform, false);
        _xpFill       = fillGo.AddComponent<Image>();
        _xpFill.color = ColXPBar;
        var fRt = fillGo.GetComponent<RectTransform>();
        fRt.anchorMin = Vector2.zero;
        fRt.anchorMax = new Vector2(0f, 1f);
        fRt.offsetMin = Vector2.zero;
        fRt.offsetMax = Vector2.zero;

        // XP numbers
        _xpText = AddText("XPTxt", panel.transform, 16, false, new Color(0.55f, 0.55f, 0.55f));
        _xpText.alignment = TextAlignmentOptions.Right;
        var xRt = _xpText.GetComponent<RectTransform>();
        xRt.anchorMin        = new Vector2(0f, 0f);
        xRt.anchorMax        = new Vector2(1f, 0f);
        xRt.pivot            = new Vector2(1f, 0f);
        xRt.anchoredPosition = new Vector2(-8f, 36f);
        xRt.sizeDelta        = new Vector2(0f, 18f);

        // ── [M] Fast Travel hint ─────────────────────────────────────
        var hint = new GameObject("FastTravelHint");
        hint.transform.SetParent(canvasT, false);
        hint.AddComponent<Image>().color = ColBg;
        var hRt = hint.GetComponent<RectTransform>();
        hRt.anchorMin        = new Vector2(0f, 0f);
        hRt.anchorMax        = new Vector2(0f, 0f);
        hRt.pivot            = new Vector2(0f, 0f);
        hRt.anchoredPosition = new Vector2(20f, 20f + 68f + 8f + 34f + 4f);
        hRt.sizeDelta        = new Vector2(320f, 34f);

        AddBorder(hint.transform, new Vector2(0,1), new Vector2(1,1), new Vector2(0,-2), Vector2.zero);
        AddBorder(hint.transform, new Vector2(0,0), new Vector2(1,0), new Vector2(0, 2), Vector2.zero);
        AddBorder(hint.transform, new Vector2(0,0), new Vector2(0,1), new Vector2(2, 0), Vector2.zero);
        AddBorder(hint.transform, new Vector2(1,0), new Vector2(1,1), new Vector2(2, 0), new Vector2(-2,0));

        var hTxt = AddText("HintTxt", hint.transform, 15, false, new Color(0.7f, 0.65f, 0.45f));
        hTxt.text      = "[M]  Fast Travel";
        hTxt.alignment = TextAlignmentOptions.Center;
        var htRt = hTxt.GetComponent<RectTransform>();
        htRt.anchorMin = Vector2.zero;
        htRt.anchorMax = Vector2.one;
        htRt.offsetMin = Vector2.zero;
        htRt.offsetMax = Vector2.zero;

        // ── [I] Inventory hint ───────────────────────────────────────
        var invHint = new GameObject("InventoryHint");
        invHint.transform.SetParent(canvasT, false);
        invHint.AddComponent<Image>().color = ColBg;
        var iRt = invHint.GetComponent<RectTransform>();
        iRt.anchorMin        = new Vector2(0f, 0f);
        iRt.anchorMax        = new Vector2(0f, 0f);
        iRt.pivot            = new Vector2(0f, 0f);
        iRt.anchoredPosition = new Vector2(20f, 20f + 68f + 8f);
        iRt.sizeDelta        = new Vector2(320f, 34f);

        AddBorder(invHint.transform, new Vector2(0,1), new Vector2(1,1), new Vector2(0,-2), Vector2.zero);
        AddBorder(invHint.transform, new Vector2(0,0), new Vector2(1,0), new Vector2(0, 2), Vector2.zero);
        AddBorder(invHint.transform, new Vector2(0,0), new Vector2(0,1), new Vector2(2, 0), Vector2.zero);
        AddBorder(invHint.transform, new Vector2(1,0), new Vector2(1,1), new Vector2(2, 0), new Vector2(-2,0));

        var iTxt = AddText("InvHintTxt", invHint.transform, 15, false, new Color(0.7f, 0.65f, 0.45f));
        iTxt.text      = "[I]  Inventory";
        iTxt.alignment = TextAlignmentOptions.Center;
        var itRt = iTxt.GetComponent<RectTransform>();
        itRt.anchorMin = Vector2.zero;
        itRt.anchorMax = Vector2.one;
        itRt.offsetMin = Vector2.zero;
        itRt.offsetMax = Vector2.zero;

        // ── Level-up notification ─────────────────────────────────────
        var notifGo = new GameObject("LevelUpNotif");
        notifGo.transform.SetParent(canvasT, false);
        var nRt = notifGo.AddComponent<RectTransform>();
        nRt.anchorMin        = new Vector2(0.5f, 0.6f);
        nRt.anchorMax        = new Vector2(0.5f, 0.6f);
        nRt.pivot            = new Vector2(0.5f, 0.5f);
        nRt.anchoredPosition = Vector2.zero;
        nRt.sizeDelta        = new Vector2(500f, 80f);

        _levelUpText = AddText("LevelUpTxt", notifGo.transform, 52, true, ColGold);
        _levelUpText.alignment = TextAlignmentOptions.Center;
        var luRt = _levelUpText.GetComponent<RectTransform>();
        luRt.anchorMin = Vector2.zero;
        luRt.anchorMax = Vector2.one;
        luRt.offsetMin = Vector2.zero;
        luRt.offsetMax = Vector2.zero;

        notifGo.SetActive(false);
    }

    void Update()
    {
        var pl = PlayerLevel.Instance;
        if (pl == null) return;

        _levelText.text = $"LV  {pl.Level}";

        int lo = pl.XPThisLevel;
        int hi = pl.XPForNextLevel;
        float t = (hi > lo) ? Mathf.Clamp01((float)(pl.XP - lo) / (hi - lo)) : 1f;

        _xpFill.GetComponent<RectTransform>().anchorMax = new Vector2(t, 1f);
        _xpText.text = $"{pl.XP - lo} / {hi - lo} xp";
    }

    void HandleLevelUp(int newLevel)
    {
        StartCoroutine(ShowLevelUpNotif(newLevel));
    }

    IEnumerator ShowLevelUpNotif(int newLevel)
    {
        var notif = _levelUpText.transform.parent.gameObject;
        _levelUpText.text  = $"LEVEL UP!  →  {newLevel}";
        _levelUpText.color = ColGold;
        notif.SetActive(true);
        notif.transform.SetAsLastSibling();

        // Fade in
        float t = 0f;
        while (t < 0.3f)
        {
            t += Time.deltaTime;
            var c = _levelUpText.color;
            c.a = Mathf.Clamp01(t / 0.3f);
            _levelUpText.color = c;
            yield return null;
        }

        yield return new WaitForSeconds(1.4f);

        // Fade out
        t = 0f;
        while (t < 0.5f)
        {
            t += Time.deltaTime;
            var c = _levelUpText.color;
            c.a = 1f - Mathf.Clamp01(t / 0.5f);
            _levelUpText.color = c;
            yield return null;
        }

        notif.SetActive(false);
    }

    void AddBorder(Transform parent, Vector2 ancMin, Vector2 ancMax, Vector2 size, Vector2 pos)
    {
        var go = new GameObject("Border");
        go.transform.SetParent(parent, false);
        go.AddComponent<Image>().color = ColBorder;
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = ancMin; r.anchorMax = ancMax;
        r.pivot = new Vector2(0f, 1f);
        r.anchoredPosition = pos; r.sizeDelta = size;
    }

    TMP_Text AddText(string goName, Transform parent, int size, bool bold, Color color)
    {
        var go  = new GameObject(goName);
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.fontSize      = size;
        tmp.fontStyle     = bold ? FontStyles.Bold : FontStyles.Normal;
        tmp.color         = color;
        tmp.raycastTarget = false;
        if (font != null) tmp.font = font;
        return tmp;
    }
}
