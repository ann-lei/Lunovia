using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class EquipmentSlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    public ItemType SlotType;
    public Image    iconImage;
    public Image    placeholderIcon;

    Canvas _canvas;
    float  _lastClickTime;

    void Awake()
    {
        _canvas = GetComponentInParent<Canvas>();

        var bg = GetComponent<Image>();
        if (bg == null)
        {
            bg = gameObject.AddComponent<Image>();
            bg.color = Color.clear;
        }
        bg.raycastTarget = true;

        if (iconImage != null)       iconImage.raycastTarget       = true;
        if (placeholderIcon != null) placeholderIcon.raycastTarget = true;

        Refresh();
    }

    public void Refresh()
    {
        ItemInstance item = null;
        bool has = InventoryManager.Instance != null &&
                   InventoryManager.Instance.Equipped.TryGetValue(SlotType, out item);

        if (iconImage != null)
        {
            iconImage.sprite  = has ? item.data.icon : null;
            iconImage.enabled = has;
        }
        if (placeholderIcon != null)
            placeholderIcon.enabled = !has;
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (InventoryManager.Instance == null ||
            !InventoryManager.Instance.Equipped.TryGetValue(SlotType, out var item))
        { e.pointerDrag = null; return; }

        ItemDrag.Begin(item.data, this, _canvas, e);
        if (iconImage != null) iconImage.enabled = false;
        if (placeholderIcon != null) placeholderIcon.enabled = true;
    }

    public void OnDrag(PointerEventData e) => ItemDrag.Move(e);

    public void OnEndDrag(PointerEventData e)
    {
        ItemDrag.End();
        Refresh();
    }

    public void OnDrop(PointerEventData e) { }

    public void OnPointerDown(PointerEventData e)
    {
        Debug.Log($"EquipmentSlot clicked: {SlotType}, gap={Time.unscaledTime - _lastClickTime}");
        if (Time.unscaledTime - _lastClickTime < 0.3f)
            InventoryManager.Instance.Unequip(SlotType);
        _lastClickTime = Time.unscaledTime;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (InventoryManager.Instance != null &&
            InventoryManager.Instance.Equipped.TryGetValue(SlotType, out var item))
            ItemTooltip.Instance?.Show(item);
    }

    public void OnPointerExit(PointerEventData e) => ItemTooltip.Instance?.Hide();

    ItemInstance FindInstanceByData(ItemData data)
    {
        foreach (var item in InventoryManager.Instance.Items)
            if (item.data == data) return item;
        return null;
    }
}
