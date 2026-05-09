using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ShopUI : MonoBehaviour
{
    public static ShopUI Instance { get; private set; }

    public TMP_FontAsset font;
    public Sprite goldIcon;

    public bool IsOpen { get; private set; }

    enum Mode { Buy, Sell }
    Mode _mode = Mode.Buy;

    GameObject   _panel;
    TMP_Text     _goldText;
    Image        _goldIconImg;
    TMP_Text     _refreshText;
    Transform    _grid;
    ShopEntry[]  _currentEntries;
    Button       _buyTabBtn;
    Button       _sellTabBtn;

    static readonly Color ColGold      = new Color(0.95f, 0.78f, 0.2f);
    static readonly Color ColBorder    = new Color(0.8f,  0.65f, 0.1f, 1f);
    static readonly Color ColBg        = new Color(0.08f, 0.06f, 0.04f, 1f);
    static readonly Color ColBtn       = new Color(0.55f, 0.42f, 0.04f, 1f);
    static readonly Color ColBtnHi     = new Color(0.78f, 0.62f, 0.08f, 1f);
    static readonly Color ColBtnPr     = new Color(0.38f, 0.28f, 0.02f, 1f);
    static readonly Color ColTabActive = new Color(0.55f, 0.42f, 0.04f, 1f);
    static readonly Color ColTabInact  = new Color(0.2f,  0.16f, 0.06f, 1f);
    static readonly Color ColSellBtn   = new Color(0.5f,  0.12f, 0.08f, 1f);
    static readonly Color ColSellBtnHi = new Color(0.75f, 0.2f,  0.12f, 1f);
    static readonly Color ColRowBg     = new Color(0.14f, 0.11f, 0.07f, 1f);

    static int SellPrice(ItemTier tier) => tier switch
    {
        ItemTier.Common    => 40,
        ItemTier.Uncommon  => 90,
        ItemTier.Rare      => 175,
        ItemTier.Epic      => 350,
        ItemTier.Legendary => 900,
        _                  => 40
    };

    void Awake()
    {
        Instance = this;
        BuildUI();
    }

    void BuildUI()
    {
        var canvasTransform = transform.parent;

        _panel = new GameObject("ShopPanel");
        _panel.transform.SetParent(canvasTransform, false);
        _panel.AddComponent<Image>().color = ColBg;
        var rt = _panel.GetComponent<RectTransform>();
        rt.anchorMin        = new Vector2(0.5f, 0.5f);
        rt.anchorMax        = new Vector2(0.5f, 0.5f);
        rt.pivot            = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta        = new Vector2(960f, 780f);

        MakeBorderBar(_panel.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 2f),  new Vector2(0f, 0f));
        MakeBorderBar(_panel.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 2f),  new Vector2(0f, 0f));
        MakeBorderBar(_panel.transform, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(2f, 0f),  new Vector2(0f, 0f));
        MakeBorderBar(_panel.transform, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(2f, 0f),  new Vector2(-2f, 0f));

        // Title
        var title = MakeText("Title", _panel.transform, 32, true, ColGold);
        title.text      = "MERCHANT";
        title.alignment = TextAlignmentOptions.Center;
        var tRt = title.GetComponent<RectTransform>();
        tRt.anchorMin        = new Vector2(0f, 1f);
        tRt.anchorMax        = new Vector2(1f, 1f);
        tRt.pivot            = new Vector2(0.5f, 1f);
        tRt.anchoredPosition = new Vector2(0f, -18f);
        tRt.sizeDelta        = new Vector2(0f, 42f);

        // Tab row  (title bottom = -18 - 42 = -60, tabs start at -68 for 8px gap)
        _buyTabBtn  = MakeTab("BuyTab",  "Buy",  new Vector2(0f,    0.5f), new Vector2(0.5f, 0.5f), -68f);
        _sellTabBtn = MakeTab("SellTab", "Sell", new Vector2(0.5f,  0.5f), new Vector2(1f,   0.5f), -68f);
        var buyRt  = _buyTabBtn.GetComponent<RectTransform>();
        var sellRt = _sellTabBtn.GetComponent<RectTransform>();
        buyRt.offsetMin  = new Vector2(2f,  buyRt.offsetMin.y);
        sellRt.offsetMax = new Vector2(-2f, sellRt.offsetMax.y);
        _buyTabBtn.onClick.AddListener(() => SwitchMode(Mode.Buy));
        _sellTabBtn.onClick.AddListener(() => SwitchMode(Mode.Sell));

        // Divider
        var div = new GameObject("Divider");
        div.transform.SetParent(_panel.transform, false);
        div.AddComponent<Image>().color = ColBorder;
        var dRt = div.GetComponent<RectTransform>();
        dRt.anchorMin        = new Vector2(0.04f, 1f);
        dRt.anchorMax        = new Vector2(0.96f, 1f);
        dRt.pivot            = new Vector2(0.5f,  1f);
        dRt.anchoredPosition = new Vector2(0f, -102f);
        dRt.sizeDelta        = new Vector2(0f, 1f);

        // Bottom bar
        var coinGo = new GameObject("GoldCoinIcon");
        coinGo.transform.SetParent(_panel.transform, false);
        _goldIconImg = coinGo.AddComponent<Image>();
        _goldIconImg.sprite = goldIcon;
        _goldIconImg.preserveAspect = true;
        _goldIconImg.raycastTarget = false;
        var ciRt = coinGo.GetComponent<RectTransform>();
        ciRt.anchorMin        = new Vector2(0f, 0f);
        ciRt.anchorMax        = new Vector2(0f, 0f);
        ciRt.pivot            = new Vector2(0f, 0f);
        ciRt.anchoredPosition = new Vector2(20f, 17f);
        ciRt.sizeDelta        = new Vector2(24f, 24f);

        _goldText           = MakeText("Gold", _panel.transform, 20, true, ColGold);
        _goldText.alignment = TextAlignmentOptions.Left;
        var gRt = _goldText.GetComponent<RectTransform>();
        gRt.anchorMin        = new Vector2(0f, 0f);
        gRt.anchorMax        = new Vector2(0.4f, 0f);
        gRt.pivot            = new Vector2(0f, 0f);
        gRt.anchoredPosition = new Vector2(50f, 14f);
        gRt.sizeDelta        = new Vector2(0f, 28f);

        _refreshText           = MakeText("Refresh", _panel.transform, 15, false, new Color(0.55f, 0.55f, 0.55f));
        _refreshText.alignment = TextAlignmentOptions.Center;
        var rRt = _refreshText.GetComponent<RectTransform>();
        rRt.anchorMin        = new Vector2(0.4f, 0f);
        rRt.anchorMax        = new Vector2(0.72f, 0f);
        rRt.pivot            = new Vector2(0.5f, 0f);
        rRt.anchoredPosition = new Vector2(0f, 14f);
        rRt.sizeDelta        = new Vector2(0f, 28f);

        var hint           = MakeText("Hint", _panel.transform, 15, false, new Color(0.55f, 0.55f, 0.55f));
        hint.text          = "[E] Close";
        hint.alignment     = TextAlignmentOptions.Right;
        var hRt = hint.GetComponent<RectTransform>();
        hRt.anchorMin        = new Vector2(0.72f, 0f);
        hRt.anchorMax        = new Vector2(1f, 0f);
        hRt.pivot            = new Vector2(1f, 0f);
        hRt.anchoredPosition = new Vector2(-20f, 14f);
        hRt.sizeDelta        = new Vector2(0f, 28f);

        // Scroll view
        var scrollGo = new GameObject("Scroll");
        scrollGo.transform.SetParent(_panel.transform, false);
        var sRt = scrollGo.AddComponent<RectTransform>();
        sRt.anchorMin = new Vector2(0f, 0f);
        sRt.anchorMax = new Vector2(1f, 1f);
        sRt.offsetMin = new Vector2(14f, 58f);
        sRt.offsetMax = new Vector2(-14f, -110f);
        var scroll = scrollGo.AddComponent<ScrollRect>();
        scroll.horizontal = false;

        var vp = new GameObject("Viewport");
        vp.transform.SetParent(scrollGo.transform, false);
        var vpRt = vp.AddComponent<RectTransform>();
        vpRt.anchorMin = Vector2.zero;
        vpRt.anchorMax = Vector2.one;
        vpRt.offsetMin = Vector2.zero;
        vpRt.offsetMax = Vector2.zero;
        vp.AddComponent<Image>().color = Color.white;
        vp.AddComponent<Mask>().showMaskGraphic = false;
        scroll.viewport = vpRt;

        var content = new GameObject("Content");
        content.transform.SetParent(vp.transform, false);
        var cRt = content.AddComponent<RectTransform>();
        cRt.anchorMin        = new Vector2(0f, 1f);
        cRt.anchorMax        = new Vector2(1f, 1f);
        cRt.pivot            = new Vector2(0.5f, 1f);
        cRt.anchoredPosition = Vector2.zero;
        cRt.sizeDelta        = Vector2.zero;
        var vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.spacing               = 6f;
        vlg.padding               = new RectOffset(0, 0, 4, 4);
        vlg.childControlHeight    = false;
        vlg.childControlWidth     = true;
        vlg.childForceExpandWidth  = true;
        vlg.childForceExpandHeight = false;
        var csf = content.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = cRt;
        _grid = content.transform;

        _panel.SetActive(false);
    }

    Button MakeTab(string goName, string label, Vector2 anchorMin, Vector2 anchorMax, float yOffset)
    {
        var go = new GameObject(goName);
        go.transform.SetParent(_panel.transform, false);
        var img = go.AddComponent<Image>();
        img.color = ColTabInact;
        var r = go.GetComponent<RectTransform>();
        r.anchorMin        = new Vector2(anchorMin.x, 1f);
        r.anchorMax        = new Vector2(anchorMax.x, 1f);
        r.pivot            = new Vector2(0.5f, 1f);
        r.anchoredPosition = new Vector2(0f, yOffset);
        r.sizeDelta        = new Vector2(0f, 34f);
        var btn = go.AddComponent<Button>();
        var cols = btn.colors;
        cols.normalColor      = ColTabInact;
        cols.highlightedColor = new Color(0.35f, 0.27f, 0.07f, 1f);
        cols.pressedColor     = ColTabActive;
        btn.colors = cols;
        var txt = MakeText("TabLabel", go.transform, 17, true, new Color(0.8f, 0.7f, 0.4f));
        txt.text      = label;
        txt.alignment = TextAlignmentOptions.Center;
        var tr = txt.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = Vector2.zero;
        tr.offsetMax = Vector2.zero;
        return btn;
    }

    void AddShopGoldIcon(Transform parent, Color tint)
    {
        var go = new GameObject("GoldIcon");
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.sprite = goldIcon;
        img.color = tint;
        img.preserveAspect = true;
        img.raycastTarget = false;
        var r = go.GetComponent<RectTransform>();
        r.anchorMin        = new Vector2(0.72f, 0.5f);
        r.anchorMax        = new Vector2(0.72f, 0.5f);
        r.pivot            = new Vector2(1f, 0.5f);
        r.anchoredPosition = new Vector2(-4f, 0f);
        r.sizeDelta        = new Vector2(26f, 26f);
    }

    void MakeBorderBar(Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 sizeDelta, Vector2 anchoredPos)
    {
        var go = new GameObject("Border");
        go.transform.SetParent(parent, false);
        go.AddComponent<Image>().color = ColBorder;
        var r = go.GetComponent<RectTransform>();
        r.anchorMin        = anchorMin;
        r.anchorMax        = anchorMax;
        r.pivot            = new Vector2(0f, 1f);
        r.anchoredPosition = anchoredPos;
        r.sizeDelta        = sizeDelta;
    }

    void SwitchMode(Mode mode)
    {
        _mode = mode;
        bool buy = mode == Mode.Buy;
        _buyTabBtn.GetComponent<Image>().color  = buy ? ColTabActive : ColTabInact;
        _sellTabBtn.GetComponent<Image>().color = buy ? ColTabInact  : ColTabActive;
        _refreshText.gameObject.SetActive(buy);
        RebuildItems();
    }

    public void Open(ShopEntry[] entries, float refreshSecondsRemaining = 0f)
    {
        if (_panel == null) return;
        _currentEntries = entries;
        _mode = Mode.Buy;
        _panel.SetActive(true);
        IsOpen = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;
        if (_goldText != null) RefreshGold();
        if (_refreshText != null) UpdateRefreshText(refreshSecondsRemaining);
        SwitchMode(Mode.Buy);
    }

    public void UpdateRefreshTimer(float secondsRemaining)
    {
        if (!IsOpen || _mode != Mode.Buy) return;
        UpdateRefreshText(secondsRemaining);
    }

    public void Close()
    {
        _panel.SetActive(false);
        IsOpen = false;
        ItemTooltip.Instance?.Hide();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
    }

    void UpdateRefreshText(float seconds)
    {
        if (_refreshText == null) return;
        int m = Mathf.FloorToInt(seconds / 60f);
        int s = Mathf.FloorToInt(seconds % 60f);
        _refreshText.text = $"Refreshes in {m}:{s:00}";
    }

    void RefreshGold()
    {
        int g = GoldSystem.Instance != null ? GoldSystem.Instance.gold : 0;
        _goldText.text = $"{g}";
    }

    void RebuildItems()
    {
        foreach (Transform child in _grid)
            Destroy(child.gameObject);

        if (_mode == Mode.Buy)
        {
            if (_currentEntries == null) return;
            foreach (var entry in _currentEntries)
                if (entry.item != null) AddBuyRow(entry);
        }
        else
        {
            var inv = InventoryManager.Instance;
            if (inv == null) return;
            foreach (var inst in inv.Items)
                if (inst?.data != null) AddSellRow(inst);
        }
    }

    void AddBuyRow(ShopEntry entry)
    {
        var row = MakeRow(entry.item);

        var priceTxt = MakeText("Price", row.transform, 22, true, ColGold);
        priceTxt.text      = goldIcon != null ? $"{entry.price}" : $"{entry.price} g";
        priceTxt.alignment = TextAlignmentOptions.Right;
        var pRt = priceTxt.GetComponent<RectTransform>();
        pRt.anchorMin        = new Vector2(0.52f, 0.5f);
        pRt.anchorMax        = new Vector2(0.72f, 0.5f);
        pRt.pivot            = new Vector2(1f, 0.5f);
        pRt.anchoredPosition = new Vector2(goldIcon != null ? -30f : 0f, 0f);
        pRt.sizeDelta        = new Vector2(0f, 28f);
        if (goldIcon != null) AddShopGoldIcon(row.transform, ColGold);

        var btn = MakeActionButton(row.transform, "Buy", ColBtn, ColBtnHi);
        var captured = entry;
        btn.onClick.AddListener(() => TryBuy(captured));
    }

    void AddSellRow(ItemInstance inst)
    {
        var row = MakeRow(inst.data);

        int price = SellPrice(inst.data.tier);
        var sellColor = new Color(0.6f, 0.85f, 0.5f);
        var priceTxt = MakeText("Price", row.transform, 22, true, sellColor);
        priceTxt.text      = goldIcon != null ? $"{price}" : $"{price} g";
        priceTxt.alignment = TextAlignmentOptions.Right;
        var pRt = priceTxt.GetComponent<RectTransform>();
        pRt.anchorMin        = new Vector2(0.52f, 0.5f);
        pRt.anchorMax        = new Vector2(0.72f, 0.5f);
        pRt.pivot            = new Vector2(1f, 0.5f);
        pRt.anchoredPosition = new Vector2(goldIcon != null ? -30f : 0f, 0f);
        pRt.sizeDelta        = new Vector2(0f, 28f);
        if (goldIcon != null) AddShopGoldIcon(row.transform, sellColor);

        var btn = MakeActionButton(row.transform, "Sell", ColSellBtn, ColSellBtnHi);
        var captured = inst;
        btn.onClick.AddListener(() => TrySell(captured));
    }

    GameObject MakeRow(ItemData data)
    {
        var row = new GameObject("Row");
        row.transform.SetParent(_grid, false);
        var rowRt = row.AddComponent<RectTransform>();
        rowRt.sizeDelta = new Vector2(0f, 90f);
        row.AddComponent<Image>().color = ColRowBg;

        var swatch = new GameObject("Swatch");
        swatch.transform.SetParent(row.transform, false);
        var swRt = swatch.AddComponent<RectTransform>();
        swRt.anchorMin        = new Vector2(0f, 0.5f);
        swRt.anchorMax        = new Vector2(0f, 0.5f);
        swRt.pivot            = new Vector2(0f, 0.5f);
        swRt.anchoredPosition = new Vector2(12f, 0f);
        swRt.sizeDelta        = new Vector2(64f, 64f);
        var swImg = swatch.AddComponent<Image>();
        if (data.icon != null) { swImg.sprite = data.icon; swImg.color = Color.white; }
        else                   { swImg.color  = data.TierColor(); }
        swImg.raycastTarget = false;

        var trigger = row.AddComponent<EventTrigger>();
        var enterEvt = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enterEvt.callback.AddListener(_ => ItemTooltip.Instance?.ShowPreview(data));
        trigger.triggers.Add(enterEvt);
        var exitEvt = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exitEvt.callback.AddListener(_ => ItemTooltip.Instance?.Hide());
        trigger.triggers.Add(exitEvt);

        var nameTxt = MakeText("Name", row.transform, 22, true, data.TierColor());
        nameTxt.text      = data.itemName;
        nameTxt.alignment = TextAlignmentOptions.Left;
        var nRt = nameTxt.GetComponent<RectTransform>();
        nRt.anchorMin        = new Vector2(0f, 0.5f);
        nRt.anchorMax        = new Vector2(0.52f, 0.5f);
        nRt.pivot            = new Vector2(0f, 0.5f);
        nRt.anchoredPosition = new Vector2(90f, 7f);
        nRt.sizeDelta        = new Vector2(0f, 26f);

        var tierTxt = MakeText("Tier", row.transform, 16, false, new Color(0.6f, 0.6f, 0.6f));
        tierTxt.text      = data.tier.ToString();
        tierTxt.alignment = TextAlignmentOptions.Left;
        var tierRt = tierTxt.GetComponent<RectTransform>();
        tierRt.anchorMin        = new Vector2(0f, 0.5f);
        tierRt.anchorMax        = new Vector2(0.52f, 0.5f);
        tierRt.pivot            = new Vector2(0f, 0.5f);
        tierRt.anchoredPosition = new Vector2(90f, -12f);
        tierRt.sizeDelta        = new Vector2(0f, 20f);

        return row;
    }

    Button MakeActionButton(Transform parent, string label, Color normal, Color highlight)
    {
        var go = new GameObject("ActionBtn");
        go.transform.SetParent(parent, false);
        var r = go.AddComponent<RectTransform>();
        r.anchorMin        = new Vector2(1f, 0.5f);
        r.anchorMax        = new Vector2(1f, 0.5f);
        r.pivot            = new Vector2(1f, 0.5f);
        r.anchoredPosition = new Vector2(-12f, 0f);
        r.sizeDelta        = new Vector2(120f, 50f);
        go.AddComponent<Image>().color = normal;
        var btn = go.AddComponent<Button>();
        var cols = btn.colors;
        cols.normalColor      = normal;
        cols.highlightedColor = highlight;
        cols.pressedColor     = new Color(normal.r * 0.6f, normal.g * 0.6f, normal.b * 0.6f, 1f);
        btn.colors = cols;
        var lbl = MakeText("Label", go.transform, 19, true, Color.white);
        lbl.text      = label;
        lbl.alignment = TextAlignmentOptions.Center;
        var lr = lbl.GetComponent<RectTransform>();
        lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one;
        lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero;
        return btn;
    }

    void TryBuy(ShopEntry entry)
    {
        var gs  = GoldSystem.Instance;
        var inv = InventoryManager.Instance;
        if (gs == null || inv == null) return;
        if (gs.gold < entry.price) { StartCoroutine(FlashGold()); return; }
        if (!inv.AddItem(entry.item)) return;
        gs.RemoveGold(entry.price);
        RefreshGold();
    }

    void TrySell(ItemInstance inst)
    {
        var gs  = GoldSystem.Instance;
        var inv = InventoryManager.Instance;
        if (gs == null || inv == null) return;
        inv.RemoveItem(inst);
        gs.AddGold(SellPrice(inst.data.tier));
        RefreshGold();
        RebuildItems();
    }

    IEnumerator FlashGold()
    {
        _goldText.color = new Color(1f, 0.25f, 0.2f);
        yield return new WaitForSeconds(0.35f);
        _goldText.color = ColGold;
    }

    TMP_Text MakeText(string name, Transform parent, int size, bool bold, Color color)
    {
        var go  = new GameObject(name);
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
