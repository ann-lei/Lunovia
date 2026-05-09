using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class FastTravelUI : MonoBehaviour
{
    public static FastTravelUI Instance { get; private set; }
    public TMP_FontAsset font;
    public Sprite goldIcon;
    public int travelCost = 50;

    public bool IsOpen { get; private set; }

    GameObject _panel;
    Transform  _list;
    TMP_Text   _notice;

    static readonly Color ColGold    = new Color(0.95f, 0.78f, 0.2f);
    static readonly Color ColBorder  = new Color(0.8f,  0.65f, 0.1f, 1f);
    static readonly Color ColBg      = new Color(0.08f, 0.06f, 0.04f, 1f);
    static readonly Color ColRowBg   = new Color(0.14f, 0.11f, 0.07f, 1f);
    static readonly Color ColRowHi   = new Color(0.28f, 0.22f, 0.06f, 1f);
    static readonly Color ColRowPr   = new Color(0.45f, 0.35f, 0.05f, 1f);
    static readonly Color ColDimmed  = new Color(0.35f, 0.35f, 0.35f, 1f);
    static readonly Color ColRed     = new Color(0.85f, 0.25f, 0.2f,  1f);

    void Awake()
    {
        Instance = this;
        BuildUI();
    }

    void BuildUI()
    {
        var canvasT = transform.parent;

        _panel = new GameObject("FastTravelPanel");
        _panel.transform.SetParent(canvasT, false);
        _panel.AddComponent<Image>().color = ColBg;
        var rt = _panel.GetComponent<RectTransform>();
        rt.anchorMin        = new Vector2(0.5f, 0.5f);
        rt.anchorMax        = new Vector2(0.5f, 0.5f);
        rt.pivot            = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta        = new Vector2(520f, 620f);

        AddBorder(_panel.transform, new Vector2(0,1), new Vector2(1,1), new Vector2(0,-2), Vector2.zero);
        AddBorder(_panel.transform, new Vector2(0,0), new Vector2(1,0), new Vector2(0, 2), Vector2.zero);
        AddBorder(_panel.transform, new Vector2(0,0), new Vector2(0,1), new Vector2(2, 0), Vector2.zero);
        AddBorder(_panel.transform, new Vector2(1,0), new Vector2(1,1), new Vector2(2, 0), new Vector2(-2,0));

        var xBtn = MakeCloseButton(_panel.transform);
        xBtn.onClick.AddListener(Close);

        var title = AddText("Title", _panel.transform, 30, true, ColGold);
        title.text      = "FAST TRAVEL";
        title.alignment = TextAlignmentOptions.Center;
        var tRt = title.GetComponent<RectTransform>();
        tRt.anchorMin        = new Vector2(0f, 1f);
        tRt.anchorMax        = new Vector2(1f, 1f);
        tRt.pivot            = new Vector2(0.5f, 1f);
        tRt.anchoredPosition = new Vector2(0f, -18f);
        tRt.sizeDelta        = new Vector2(0f, 40f);

        var div = new GameObject("Div");
        div.transform.SetParent(_panel.transform, false);
        div.AddComponent<Image>().color = ColBorder;
        var dRt = div.GetComponent<RectTransform>();
        dRt.anchorMin        = new Vector2(0.04f, 1f);
        dRt.anchorMax        = new Vector2(0.96f, 1f);
        dRt.pivot            = new Vector2(0.5f, 1f);
        dRt.anchoredPosition = new Vector2(0f, -66f);
        dRt.sizeDelta        = new Vector2(0f, 1f);

        var hint = AddText("Hint", _panel.transform, 14, false, new Color(0.5f, 0.5f, 0.5f));
        hint.text      = "[M] Close";
        hint.alignment = TextAlignmentOptions.Right;
        var hRt = hint.GetComponent<RectTransform>();
        hRt.anchorMin        = new Vector2(0f, 0f);
        hRt.anchorMax        = new Vector2(1f, 0f);
        hRt.pivot            = new Vector2(1f, 0f);
        hRt.anchoredPosition = new Vector2(-16f, 14f);
        hRt.sizeDelta        = new Vector2(0f, 22f);

        // Notice text (gold deducted / not enough gold)
        _notice = AddText("Notice", _panel.transform, 16, true, ColGold);
        _notice.alignment = TextAlignmentOptions.Center;
        var nRt = _notice.GetComponent<RectTransform>();
        nRt.anchorMin        = new Vector2(0f, 0f);
        nRt.anchorMax        = new Vector2(1f, 0f);
        nRt.pivot            = new Vector2(0.5f, 0f);
        nRt.anchoredPosition = new Vector2(0f, 38f);
        nRt.sizeDelta        = new Vector2(0f, 24f);
        _notice.gameObject.SetActive(false);

        var scrollGo = new GameObject("Scroll");
        scrollGo.transform.SetParent(_panel.transform, false);
        var sRt = scrollGo.AddComponent<RectTransform>();
        sRt.anchorMin = new Vector2(0f, 0f);
        sRt.anchorMax = new Vector2(1f, 1f);
        sRt.offsetMin = new Vector2(14f, 50f);
        sRt.offsetMax = new Vector2(-14f, -74f);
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
        vlg.spacing               = 8f;
        vlg.padding               = new RectOffset(0, 0, 6, 6);
        vlg.childControlHeight    = false;
        vlg.childControlWidth     = true;
        vlg.childForceExpandWidth  = true;
        vlg.childForceExpandHeight = false;
        var csf = content.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = cRt;
        _list = content.transform;

        _panel.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
        {
            if (IsOpen) Close();
            else        Open();
        }
    }

    void Open()
    {
        var checkpoints = CheckpointManager.Instance?.GetActivated();
        if (checkpoints == null || checkpoints.Count == 0) return;

        foreach (Transform child in _list) Destroy(child.gameObject);

        var playerObj = GameObject.FindGameObjectWithTag("Player");
        Vector3 playerPos = playerObj != null ? playerObj.transform.position : Vector3.zero;

        Checkpoint nearest = null;
        float minDist = float.MaxValue;
        foreach (var cp in checkpoints)
        {
            float d = Vector3.Distance(playerPos, cp.Position);
            if (d < minDist) { minDist = d; nearest = cp; }
        }

        foreach (var cp in checkpoints)
            AddRow(cp, cp == nearest);

        _panel.SetActive(true);
        IsOpen = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;
    }

    void Close()
    {
        _panel.SetActive(false);
        IsOpen = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
    }

    void AddRow(Checkpoint cp, bool isCurrent)
    {
        var row = new GameObject("Row");
        row.transform.SetParent(_list, false);
        var rowRt = row.AddComponent<RectTransform>();
        rowRt.sizeDelta = new Vector2(0f, 70f);

        if (isCurrent)
        {
            row.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.1f, 1f);

            var lbl = AddText("Name", row.transform, 20, true, ColDimmed);
            lbl.text      = cp.gameObject.name;
            lbl.alignment = TextAlignmentOptions.Left;
            var lRt = lbl.GetComponent<RectTransform>();
            lRt.anchorMin        = new Vector2(0f, 0.5f);
            lRt.anchorMax        = new Vector2(1f, 0.5f);
            lRt.pivot            = new Vector2(0f, 0.5f);
            lRt.anchoredPosition = new Vector2(20f, 6f);
            lRt.sizeDelta        = new Vector2(-20f, 28f);

            var sub = AddText("Here", row.transform, 14, false, ColDimmed);
            sub.text      = "You are here";
            sub.alignment = TextAlignmentOptions.Left;
            var sRt = sub.GetComponent<RectTransform>();
            sRt.anchorMin        = new Vector2(0f, 0.5f);
            sRt.anchorMax        = new Vector2(1f, 0.5f);
            sRt.pivot            = new Vector2(0f, 0.5f);
            sRt.anchoredPosition = new Vector2(20f, -12f);
            sRt.sizeDelta        = new Vector2(-20f, 20f);
        }
        else
        {
            int gold = GoldSystem.Instance != null ? GoldSystem.Instance.gold : 0;
            bool canAfford = gold >= travelCost;

            var img = row.AddComponent<Image>();
            img.color = canAfford ? ColRowBg : new Color(0.1f, 0.08f, 0.06f, 1f);

            var btn = row.AddComponent<Button>();
            btn.interactable = canAfford;
            if (canAfford)
            {
                var cols = btn.colors;
                cols.normalColor      = ColRowBg;
                cols.highlightedColor = ColRowHi;
                cols.pressedColor     = ColRowPr;
                btn.colors = cols;
            }

            var nameColor = canAfford ? ColGold : ColDimmed;
            var lbl = AddText("Name", row.transform, 22, true, nameColor);
            lbl.text      = cp.gameObject.name;
            lbl.alignment = TextAlignmentOptions.Left;
            var lRt = lbl.GetComponent<RectTransform>();
            lRt.anchorMin        = new Vector2(0f, 0.5f);
            lRt.anchorMax        = new Vector2(1f, 0.5f);
            lRt.pivot            = new Vector2(0f, 0.5f);
            lRt.anchoredPosition = new Vector2(20f, 8f);
            lRt.sizeDelta        = new Vector2(-140f, 28f);

            // Cost: amount text + gold icon
            var costColor = canAfford ? ColGold : ColRed;
            var costAmt = AddText("CostAmt", row.transform, 18, true, costColor);
            costAmt.text      = goldIcon != null ? $"{travelCost}" : $"{travelCost}g";
            costAmt.alignment = TextAlignmentOptions.Right;
            var caRt = costAmt.GetComponent<RectTransform>();
            caRt.anchorMin        = new Vector2(1f, 0.5f);
            caRt.anchorMax        = new Vector2(1f, 0.5f);
            caRt.pivot            = new Vector2(1f, 0.5f);
            caRt.anchoredPosition = new Vector2(goldIcon != null ? -48f : -20f, 8f);
            caRt.sizeDelta        = new Vector2(80f, 28f);
            if (goldIcon != null) AddGoldIcon(row.transform, new Vector2(-22f, 8f), 22f, costColor);

            var subColor = canAfford ? new Color(0.6f, 0.6f, 0.6f) : ColRed;
            var subText  = canAfford ? "Click to travel" : "Not enough gold";
            var sub = AddText("Travel", row.transform, 14, false, subColor);
            sub.text      = subText;
            sub.alignment = TextAlignmentOptions.Left;
            var sRt = sub.GetComponent<RectTransform>();
            sRt.anchorMin        = new Vector2(0f, 0.5f);
            sRt.anchorMax        = new Vector2(1f, 0.5f);
            sRt.pivot            = new Vector2(0f, 0.5f);
            sRt.anchoredPosition = new Vector2(20f, -10f);
            sRt.sizeDelta        = new Vector2(-20f, 20f);

            if (canAfford)
            {
                var captured = cp;
                btn.onClick.AddListener(() => TravelTo(captured));
            }
        }
    }

    void TravelTo(Checkpoint cp)
    {
        if (GoldSystem.Instance != null)
            GoldSystem.Instance.RemoveGold(travelCost);

        Close();
        StartCoroutine(DoTravel(cp.Position, cp.gameObject.name));
    }

    IEnumerator DoTravel(Vector3 destination, string shrineLabel)
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null) yield break;

        var cc = playerObj.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        playerObj.transform.position = new Vector3(destination.x, destination.y + 0.5f, destination.z);
        Physics.SyncTransforms();
        yield return new WaitForSeconds(0.1f);
        if (cc != null) cc.enabled = true;
        playerObj.GetComponent<PlayerController>()?.ResetVelocity();
        ThirdPersonCamera.Instance?.SnapToTarget();
        ThirdPersonCamera.Instance?.LockCursor();

        ShowNotice($"Traveled to {shrineLabel}  -{travelCost}g", ColGold);
    }

    void ShowNotice(string msg, Color color)
    {
        StopCoroutine("FadeNotice");
        _notice.text  = msg;
        _notice.color = color;
        _notice.gameObject.SetActive(true);
        StartCoroutine(FadeNotice());
    }

    IEnumerator FadeNotice()
    {
        yield return new WaitForSeconds(2f);
        float t = 0f;
        var c = _notice.color;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * 2f;
            _notice.color = new Color(c.r, c.g, c.b, Mathf.Lerp(1f, 0f, t));
            yield return null;
        }
        _notice.gameObject.SetActive(false);
    }

    void AddGoldIcon(Transform parent, Vector2 anchoredPos, float size, Color tint)
    {
        var go = new GameObject("GoldIcon");
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.sprite = goldIcon;
        img.color = tint;
        img.preserveAspect = true;
        img.raycastTarget = false;
        var r = go.GetComponent<RectTransform>();
        r.anchorMin        = new Vector2(1f, 0.5f);
        r.anchorMax        = new Vector2(1f, 0.5f);
        r.pivot            = new Vector2(1f, 0.5f);
        r.anchoredPosition = anchoredPos;
        r.sizeDelta        = new Vector2(size, size);
    }

    Button MakeCloseButton(Transform parent)
    {
        var go = new GameObject("CloseBtn");
        go.transform.SetParent(parent, false);
        var r = go.AddComponent<RectTransform>();
        r.anchorMin        = new Vector2(1f, 1f);
        r.anchorMax        = new Vector2(1f, 1f);
        r.pivot            = new Vector2(1f, 1f);
        r.anchoredPosition = new Vector2(-6f, -6f);
        r.sizeDelta        = new Vector2(36f, 36f);
        go.AddComponent<Image>().color = new Color(0.5f, 0.1f, 0.08f, 1f);
        var btn = go.AddComponent<Button>();
        var cols = btn.colors;
        cols.normalColor      = new Color(0.5f,  0.1f,  0.08f, 1f);
        cols.highlightedColor = new Color(0.75f, 0.18f, 0.12f, 1f);
        cols.pressedColor     = new Color(0.3f,  0.06f, 0.04f, 1f);
        btn.colors = cols;
        var lbl = AddText("X", go.transform, 20, true, Color.white);
        lbl.text      = "X";
        lbl.alignment = TextAlignmentOptions.Center;
        var lr = lbl.GetComponent<RectTransform>();
        lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one;
        lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero;
        return btn;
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
