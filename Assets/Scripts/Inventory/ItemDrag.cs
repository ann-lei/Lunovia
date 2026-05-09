using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public static class ItemDrag
{
    public static ItemData    Item;
    public static object      Source;

    static GameObject _floatIcon;
    static Canvas     _canvas;

    public static void Begin(ItemData item, object source, Canvas canvas, PointerEventData e)
    {
        Item    = item;
        Source  = source;
        _canvas = canvas;

        _floatIcon = new GameObject("DragIcon");
        _floatIcon.transform.SetParent(canvas.transform, false);
        _floatIcon.transform.SetAsLastSibling();

        var img = _floatIcon.AddComponent<Image>();
        img.sprite        = item.icon;
        img.raycastTarget = false;

        var rt = _floatIcon.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(60f, 60f);

        Move(e);
    }

    public static void Move(PointerEventData e)
    {
        if (_floatIcon == null || _canvas == null) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _canvas.GetComponent<RectTransform>(), e.position, _canvas.worldCamera, out var pos);
        _floatIcon.GetComponent<RectTransform>().localPosition = pos;
    }

    public static void End()
    {
        if (_floatIcon != null) Object.Destroy(_floatIcon);
        Item   = null;
        Source = null;
    }
}
