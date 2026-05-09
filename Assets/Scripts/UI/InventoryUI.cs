using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set; }

    public TMP_FontAsset font;
    public RenderTexture characterRT;
    public Sprite goldIcon;

    public bool _open;

    InventorySlot[] _slots      = new InventorySlot[16];
    EquipmentSlot[] _equipSlots = new EquipmentSlot[4];

    TMP_Text _goldText;
    TMP_Text _levelVal, _hpVal, _atkVal, _defVal;
    GameObject _panel;

    static readonly Color ColGold   = new Color(0.95f, 0.78f, 0.20f);
    static readonly Color ColBorder = new Color(0.80f, 0.65f, 0.10f, 1f);
    static readonly Color ColBg     = new Color(0.08f, 0.06f, 0.03f, 1f);
    static readonly Color ColSlot   = new Color(0.18f, 0.14f, 0.08f, 1f);

    void Awake() { Instance = this; BuildUI(); }

    void Start()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnChanged += Refresh;
        if (GoldSystem.Instance != null)
            GoldSystem.Instance.OnGoldChanged += _ => RefreshGold();
        PlayerLevel.OnLevelUp += _ => { if (_open) RefreshStats(); };
    }

    void BuildUI()
    {
        var canvasT = transform.parent;

        // ── Panel ────────────────────────────────────────────────────────
        _panel = New("InvPanel", canvasT);
        _panel.AddComponent<Image>().color = ColBg;
        var pRt = _panel.GetComponent<RectTransform>();
        pRt.anchorMin = pRt.anchorMax = new Vector2(0.5f, 0.5f);
        pRt.pivot = new Vector2(0.5f, 0.5f);
        pRt.anchoredPosition = Vector2.zero;
        pRt.sizeDelta = new Vector2(960f, 720f);
        Borders(_panel.transform, 3f);

        // ── Title ────────────────────────────────────────────────────────
        var title = Txt("Title", _panel.transform, 44, true, ColGold);
        title.text = "INVENTORY"; title.alignment = TextAlignmentOptions.Center;
        Place(title, new Vector2(0,1), new Vector2(1,1), new Vector2(0.5f,1), new Vector2(0,-12), new Vector2(0,48));
        HLine(_panel.transform, -65f, 0.02f, 0.98f);

        // ── Vertical divider ─────────────────────────────────────────────
        var vd = New("VDiv", _panel.transform);
        vd.AddComponent<Image>().color = ColBorder;
        var vdRt = vd.GetComponent<RectTransform>();
        vdRt.anchorMin = new Vector2(0.50f, 0f); vdRt.anchorMax = new Vector2(0.50f, 1f);
        vdRt.offsetMin = new Vector2(-1f, 48f);  vdRt.offsetMax = new Vector2(1f, -68f);

        // ── X button ─────────────────────────────────────────────────────
        BuildCloseButton();

        // ── Left: equipment paper doll ───────────────────────────────────
        BuildEquipSection();

        // ── Right: grid + stats ──────────────────────────────────────────
        BuildGridSection();

        _panel.SetActive(false);
    }

    void BuildEquipSection()
    {
        // Character preview — fixed size, centered in left section
        var prev = New("CharPreview", _panel.transform);
        var raw  = prev.AddComponent<RawImage>();
        raw.texture = characterRT; raw.raycastTarget = false;
        if (characterRT == null) raw.color = new Color(0.05f, 0.04f, 0.02f, 1f);
        var pr = prev.GetComponent<RectTransform>();
        pr.anchorMin = pr.anchorMax = new Vector2(0.250f, 0.5f);
        pr.pivot = new Vector2(0.5f, 0.5f);
        pr.anchoredPosition = new Vector2(0f, -10f);
        pr.sizeDelta = new Vector2(400f, 560f);

        // Preview 400x560, center (240, 350). Slots placed over character body parts.
        // Head ~490px from bottom → Helmet just above: y=(490+50)/720=0.750.
        // Torso ~390px → Weapon/Chest at y=390/720=0.542.
        // Feet ~160px → Boots just below: y=(160-50)/720=0.153.
        // Weapon x: character left side = 0.105. Chest x: right side = 0.395.
        _equipSlots[0] = EquipSlot(ItemType.Helmet, new Vector2(0.250f, 0.740f), "Helmet");
        _equipSlots[1] = EquipSlot(ItemType.Weapon, new Vector2(0.105f, 0.542f), "Weapon");
        _equipSlots[2] = EquipSlot(ItemType.Chest,  new Vector2(0.395f, 0.542f), "Chest");
        _equipSlots[3] = EquipSlot(ItemType.Boots,  new Vector2(0.250f, 0.200f), "Boots");

        // Gold coin icon
        var coinGo = New("CoinIcon", _panel.transform);
        var coinImg = coinGo.AddComponent<Image>();
        coinImg.sprite = goldIcon;
        coinImg.preserveAspect = true;
        var coinRt = coinGo.GetComponent<RectTransform>();
        coinRt.anchorMin = coinRt.anchorMax = new Vector2(0f, 0f);
        coinRt.pivot = new Vector2(0f, 0f);
        coinRt.anchoredPosition = new Vector2(14f, 16f); coinRt.sizeDelta = new Vector2(30f, 30f);

        // Gold amount
        _goldText = Txt("Gold", _panel.transform, 28, true, ColGold);
        _goldText.text = "0";
        var gr = _goldText.GetComponent<RectTransform>();
        gr.anchorMin = new Vector2(0f,0f); gr.anchorMax = new Vector2(0.50f,0f);
        gr.pivot = new Vector2(0f,0f); gr.anchoredPosition = new Vector2(50f,14f); gr.sizeDelta = new Vector2(0f,32f);
    }

    EquipmentSlot EquipSlot(ItemType type, Vector2 center, string label)
    {
        const float S = 84f;
        var go = New($"Eq_{type}", _panel.transform);
        go.AddComponent<Image>().color = ColSlot;
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = center;
        r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = Vector2.zero; r.sizeDelta = new Vector2(S, S);
        Borders(go.transform, 2f);

        var lbl = Txt("Lbl", go.transform, 16, false, new Color(0.65f, 0.58f, 0.35f));
        lbl.text = label; lbl.alignment = TextAlignmentOptions.Center;
        var lr = lbl.GetComponent<RectTransform>();
        lr.anchorMin = new Vector2(0,0); lr.anchorMax = new Vector2(1,0);
        lr.pivot = new Vector2(0.5f,1); lr.anchoredPosition = new Vector2(0,-4); lr.sizeDelta = new Vector2(0,16);

        var iGo = New("Icon", go.transform);
        var icon = iGo.AddComponent<Image>(); icon.enabled = false; icon.raycastTarget = true;
        Stretch(iGo.GetComponent<RectTransform>(), 6f);

        var phGo = New("Ph", go.transform);
        var ph = phGo.AddComponent<Image>();
        ph.color = new Color(0.28f, 0.22f, 0.08f, 0.5f); ph.raycastTarget = false;
        Stretch(phGo.GetComponent<RectTransform>(), 16f);

        var slot = go.AddComponent<EquipmentSlot>();
        slot.SlotType = type; slot.iconImage = icon; slot.placeholderIcon = ph;
        return slot;
    }

    void BuildGridSection()
    {
        // Panel 960x720. Divider at 720-65=655px from bottom, stats top=77px → 578px available.
        // Grid+label=408px. Center: pad=(578-408)/2=85 → grid bottom=77+85=162px.
        // BACKPACK label bottom=162+384+6=552px from panel bottom.
        var lbl = Txt("BpLbl", _panel.transform, 18, false, new Color(0.55f, 0.52f, 0.35f));
        lbl.text = "BACKPACK"; lbl.alignment = TextAlignmentOptions.Left;
        Place(lbl, new Vector2(0.52f,0f), new Vector2(1f,0f), new Vector2(0f,0f), new Vector2(8f,582f), new Vector2(0f,18f));

        var grid = New("Grid", _panel.transform);
        var gRt  = grid.GetComponent<RectTransform>();
        gRt.anchorMin = new Vector2(0.52f,0f); gRt.anchorMax = new Vector2(1f,0f);
        gRt.pivot = new Vector2(0.5f,0f);
        gRt.anchoredPosition = new Vector2(-8f, 132f);
        gRt.sizeDelta        = new Vector2(-12f, (105f+8f)*4f-8f);

        var glg = grid.AddComponent<GridLayoutGroup>();
        glg.cellSize        = new Vector2(105f,105f);
        glg.spacing         = new Vector2(8f,8f);
        glg.startCorner     = GridLayoutGroup.Corner.UpperLeft;
        glg.startAxis       = GridLayoutGroup.Axis.Horizontal;
        glg.childAlignment  = TextAnchor.UpperCenter;
        glg.constraint      = GridLayoutGroup.Constraint.FixedColumnCount;
        glg.constraintCount = 4;

        for (int i = 0; i < 16; i++)
        {
            var sGo = New($"S{i}", grid.transform);
            sGo.AddComponent<Image>().color = ColSlot;
            Borders(sGo.transform, 2f);

            var sbGo = New("Bg", sGo.transform); var sb = sbGo.AddComponent<Image>();
            sb.color = new Color(1,1,1,0); sb.raycastTarget = false;
            FillAll(sbGo.GetComponent<RectTransform>());

            var iGo = New("Icon", sGo.transform);
            var icon = iGo.AddComponent<Image>(); icon.enabled = false; icon.raycastTarget = true;
            Stretch(iGo.GetComponent<RectTransform>(), 6f);

            _slots[i] = sGo.AddComponent<InventorySlot>();
            _slots[i].iconImage = icon; _slots[i].slotBackground = sb;
        }

        BuildStats();
    }

    void BuildStats()
    {
        var bar = New("Stats", _panel.transform);
        bar.AddComponent<Image>().color = ColBg;
        var bRt = bar.GetComponent<RectTransform>();
        bRt.anchorMin = new Vector2(0.52f,0f); bRt.anchorMax = new Vector2(1f,0f);
        bRt.pivot = new Vector2(0.5f,0f); bRt.anchoredPosition = new Vector2(-8f,3f); bRt.sizeDelta = new Vector2(-18f,74f);

        var topLine = New("TL", bar.transform); topLine.AddComponent<Image>().color = ColBorder;
        var tlRt = topLine.GetComponent<RectTransform>();
        tlRt.anchorMin = new Vector2(0,1); tlRt.anchorMax = new Vector2(1,1);
        tlRt.pivot = new Vector2(0.5f,1); tlRt.anchoredPosition = Vector2.zero; tlRt.sizeDelta = new Vector2(0,1);

        string[] names  = { "LEVEL", "HP", "ATTACK", "DEFENSE" };
        float[]  xAnch  = { 0.125f, 0.375f, 0.625f, 0.875f };
        TMP_Text lv=null, hp=null, atk=null, def=null;

        for (int i = 0; i < 4; i++)
        {
            var col = New($"C{i}", bar.transform);
            var cRt = col.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(xAnch[i]-0.125f, 0f);
            cRt.anchorMax = new Vector2(xAnch[i]+0.125f, 1f);
            cRt.offsetMin = cRt.offsetMax = Vector2.zero;

            var l = Txt("L", col.transform, 14, false, new Color(0.55f,0.50f,0.30f));
            l.text = names[i]; l.alignment = TextAlignmentOptions.Center;
            Place(l, new Vector2(0,1), new Vector2(1,1), new Vector2(0.5f,1), new Vector2(0,-10), new Vector2(0,16));

            var v = Txt("V", col.transform, 26, true, ColGold);
            v.text = "-"; v.alignment = TextAlignmentOptions.Center;
            Place(v, new Vector2(0,1), new Vector2(1,1), new Vector2(0.5f,1), new Vector2(0,-28), new Vector2(0,30));

            if (i == 0) lv  = v;
            if (i == 1) hp  = v;
            if (i == 2) atk = v;
            if (i == 3) def = v;
        }

        _levelVal = lv; _hpVal = hp; _atkVal = atk; _defVal = def;
    }

    void BuildCloseButton()
    {
        var go = New("CloseBtn", _panel.transform);
        go.AddComponent<Image>().color = new Color(0.45f,0.08f,0.06f,1f);
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = new Vector2(1f,1f);
        r.pivot = new Vector2(1f,1f); r.anchoredPosition = new Vector2(-4f,-4f); r.sizeDelta = new Vector2(42f,42f);
        Borders(go.transform, 1.5f);
        var btn = go.AddComponent<Button>();
        var c = btn.colors;
        c.normalColor = new Color(0.45f,0.08f,0.06f,1f);
        c.highlightedColor = new Color(0.70f,0.15f,0.10f,1f);
        c.pressedColor = new Color(0.25f,0.04f,0.03f,1f);
        btn.colors = c;
        var xGo = New("X", go.transform); FillAll(xGo.GetComponent<RectTransform>());
        var x = xGo.AddComponent<TextMeshProUGUI>();
        x.text = "X"; x.fontSize = 20; x.fontStyle = FontStyles.Bold;
        x.color = Color.white; x.alignment = TextAlignmentOptions.Center; x.raycastTarget = false;
        if (font != null) x.font = font;
        btn.onClick.AddListener(Toggle);
        go.transform.SetAsLastSibling();
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    GameObject New(string name, Transform parent)
    {
        var go = new GameObject(name);
        go.AddComponent<RectTransform>();
        go.transform.SetParent(parent, false);
        return go;
    }

    TMP_Text Txt(string name, Transform parent, int size, bool bold, Color color)
    {
        var go  = New(name, parent);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.fontSize = size; tmp.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        tmp.color = color; tmp.raycastTarget = false;
        if (font != null) tmp.font = font;
        return tmp;
    }

    void Place(Component c, Vector2 a0, Vector2 a1, Vector2 piv, Vector2 pos, Vector2 sz)
    {
        var r = c.GetComponent<RectTransform>();
        r.anchorMin = a0; r.anchorMax = a1; r.pivot = piv;
        r.anchoredPosition = pos; r.sizeDelta = sz;
    }

    void Borders(Transform t, float w)
    {
        void B(Vector2 a0, Vector2 a1, Vector2 sz, Vector2 pos)
        {
            var g = New("B", t); g.AddComponent<Image>().color = ColBorder;
            var r = g.GetComponent<RectTransform>();
            r.anchorMin=a0; r.anchorMax=a1; r.pivot=new Vector2(0,1);
            r.anchoredPosition=pos; r.sizeDelta=sz;
        }
        B(new Vector2(0,1),new Vector2(1,1),new Vector2(0, w), Vector2.zero);           // top — inset
        B(new Vector2(0,0),new Vector2(1,0),new Vector2(0, w), new Vector2(0, w));    // bottom — inset
        B(new Vector2(0,0),new Vector2(0,1),new Vector2(w, 0), Vector2.zero);
        B(new Vector2(1,0),new Vector2(1,1),new Vector2(w, 0), new Vector2(-w,0));
    }

    void HLine(Transform parent, float y, float x0, float x1)
    {
        var g = New("L", parent); g.AddComponent<Image>().color = ColBorder;
        var r = g.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(x0,1); r.anchorMax = new Vector2(x1,1);
        r.pivot = new Vector2(0.5f,1); r.anchoredPosition = new Vector2(0,y); r.sizeDelta = new Vector2(0,1);
    }

    void FillAll(RectTransform r)
    {
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
    }

    void Stretch(RectTransform r, float inset)
    {
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = new Vector2(inset, inset); r.offsetMax = new Vector2(-inset, -inset);
    }

    // ── Logic ─────────────────────────────────────────────────────────────

    void Update()
    {
        if (Keyboard.current.iKey.wasPressedThisFrame) Toggle();
    }

    void Toggle()
    {
        _open = !_open;
        _panel.SetActive(_open);
        if (_open)
        {
            Refresh();
            StartCoroutine(DelayedRefreshStats());
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible   = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible   = false;
            ItemTooltip.Instance?.Hide();
        }
    }

    void Refresh()
    {
        if (!_open) return;
        if (InventoryManager.Instance == null) return;
        var items = InventoryManager.Instance.Items;
        for (int i = 0; i < _slots.Length; i++)
            _slots[i]?.SetItem(i < items.Count ? items[i] : null);
        foreach (var eq in _equipSlots) eq?.Refresh();
        RefreshStats();
        RefreshGold();
    }

    System.Collections.IEnumerator DelayedRefreshStats()
    {
        yield return null;
        RefreshStats();
    }

    void RefreshStats()
    {
        var inv = InventoryManager.Instance;
        var hp  = PlayerHealth.Instance;
        var pl  = PlayerLevel.Instance;
        if (_levelVal != null) _levelVal.text = pl  != null ? $"{pl.Level}" : "1";
        if (_hpVal    != null) _hpVal.text    = hp  != null ? $"{hp.currentHealth}/{hp.maxHealth}" : "-";
        if (_atkVal   != null) _atkVal.text   = $"{20 + (inv?.TotalAttack() ?? 0) + (pl?.LevelAttackBonus ?? 0)}";
        if (_defVal   != null) _defVal.text   = $"{inv?.TotalDefense() ?? 0}";
    }

    void RefreshGold()
    {
        if (_goldText != null)
            _goldText.text = $"{(GoldSystem.Instance != null ? GoldSystem.Instance.gold : 0)}";
    }
}
