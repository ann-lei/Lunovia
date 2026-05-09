using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class ItemTooltip : MonoBehaviour
{
    public static ItemTooltip Instance { get; private set; }

    public Sprite        backgroundSprite;
    public TMP_FontAsset font;

    RectTransform _rect;
    RectTransform _canvasRect;
    TMP_Text      _nameText;
    TMP_Text      _tierText;
    TMP_Text      _statsText;

    const float W = 380f;
    const float H = 230f;

    void Awake()
    {
        Instance    = this;
        _canvasRect = GetComponentInParent<Canvas>().GetComponent<RectTransform>();

        var bg = gameObject.AddComponent<Image>();
        bg.color         = Color.white;
        bg.sprite        = backgroundSprite;
        bg.type          = Image.Type.Sliced;
        bg.raycastTarget = false;


        _rect           = GetComponent<RectTransform>();
        _rect.sizeDelta = new Vector2(W, H);
        _rect.pivot     = new Vector2(0f, 1f);

        _nameText  = MakeText("TT_Name",  26, true);
        _nameText.alignment = TextAlignmentOptions.Center;
        var nr = _nameText.GetComponent<RectTransform>();
        nr.anchoredPosition = new Vector2(0, -12);
        nr.sizeDelta        = new Vector2(-20, 45);

        _tierText = MakeText("TT_Tier", 16, false);
        _tierText.alignment = TextAlignmentOptions.Center;
        _tierText.fontStyle = FontStyles.Italic;
        var tr = _tierText.GetComponent<RectTransform>();
        tr.anchoredPosition = new Vector2(0, -42);
        tr.sizeDelta        = new Vector2(-20, 28);

        // Divider line
        var line = new GameObject("TT_Line");
        line.transform.SetParent(transform, false);
        var lineImg = line.AddComponent<Image>();
        lineImg.color        = new Color(0.6f, 0.5f, 0.2f, 0.8f);
        lineImg.raycastTarget = false;
        var lr = line.GetComponent<RectTransform>();
        lr.anchorMin        = new Vector2(0, 1);
        lr.anchorMax        = new Vector2(1, 1);
        lr.pivot            = new Vector2(0.5f, 1);
        lr.anchoredPosition = new Vector2(0, -75);
        lr.sizeDelta        = new Vector2(-20, 2);

        _statsText = MakeText("TT_Stats", 21, false);
        var sr = _statsText.GetComponent<RectTransform>();
        sr.anchoredPosition = new Vector2(20, -85);
        sr.sizeDelta        = new Vector2(-20, 130);

        gameObject.SetActive(false);
    }

    void MakeBorder(string goName, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        var go  = new GameObject("TT_Border_" + goName);
        go.transform.SetParent(transform, false);
        var img = go.AddComponent<Image>();
        img.color         = new Color(0.8f, 0.65f, 0.2f, 1f);
        img.raycastTarget = false;
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = anchorMin;
        r.anchorMax = anchorMax;
        r.offsetMin = offsetMin;
        r.offsetMax = offsetMax;
    }

    TMP_Text MakeText(string goName, int size, bool bold)
    {
        var go  = new GameObject(goName);
        go.transform.SetParent(transform, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.fontSize      = size;
        tmp.fontStyle     = bold ? FontStyles.Bold : FontStyles.Normal;
        tmp.raycastTarget = false;
        if (font != null) tmp.font = font;
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0, 1);
        r.anchorMax = new Vector2(1, 1);
        r.pivot     = new Vector2(0, 1);
        return tmp;
    }

    public void Show(ItemInstance item)
    {
        if (item == null) { Hide(); return; }
        string hex = ColorUtility.ToHtmlStringRGB(item.data.TierColor());
        _nameText.text = $"<color=#{hex}>{item.data.itemName}</color>";
        _tierText.text = $"<color=#{hex}>{item.data.tier}</color>";
        string s = "";
        if (item.attackBonus  > 0) s += $"Attack      <color=#FFD700>+{item.attackBonus}</color>\n";
        if (item.defenseBonus > 0) s += $"Defense    <color=#FFD700>+{item.defenseBonus}</color>\n";
        if (item.healthBonus  > 0) s += $"Health       <color=#FFD700>+{item.healthBonus}</color>\n";
        if (item.staminaBonus > 0) s += $"Stamina    <color=#FFD700>+{item.staminaBonus}</color>\n";
        if (item.speedBonus   > 0) s += $"Speed       <color=#FFD700>+{item.speedBonus}</color>";
        _statsText.text = s;
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
        FollowMouse();
    }

    public void ShowPreview(ItemData data)
    {
        if (data == null) { Hide(); return; }
        string hex = ColorUtility.ToHtmlStringRGB(data.TierColor());
        _nameText.text = $"<color=#{hex}>{data.itemName}</color>";
        _tierText.text = $"<color=#{hex}>{data.tier}</color>";
        string s = "";
        if (data.attackRange  != null && data.attackRange.max  > 0) s += $"Attack      <color=#FFD700>{data.attackRange.min}-{data.attackRange.max}</color>\n";
        if (data.defenseRange != null && data.defenseRange.max > 0) s += $"Defense    <color=#FFD700>{data.defenseRange.min}-{data.defenseRange.max}</color>\n";
        if (data.healthRange  != null && data.healthRange.max  > 0) s += $"Health       <color=#FFD700>{data.healthRange.min}-{data.healthRange.max}</color>\n";
        if (data.staminaRange != null && data.staminaRange.max > 0) s += $"Stamina    <color=#FFD700>{data.staminaRange.min}-{data.staminaRange.max}</color>\n";
        if (data.speedRange   != null && data.speedRange.max   > 0) s += $"Speed       <color=#FFD700>{data.speedRange.min}-{data.speedRange.max}</color>";
        _statsText.text = s;
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
        FollowMouse();
    }

    public void Hide() => gameObject.SetActive(false);

    void Update() { if (gameObject.activeSelf) FollowMouse(); }

    void FollowMouse()
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _canvasRect, Mouse.current.position.ReadValue(), null, out var local);
        float x = local.x + 15f;
        float y = local.y - 15f;
        if (x + W >  _canvasRect.sizeDelta.x * 0.5f) x = local.x - W - 15f;
        if (y - H < -_canvasRect.sizeDelta.y * 0.5f) y = local.y + H + 15f;
        _rect.localPosition = new Vector2(x, y);
    }
}
