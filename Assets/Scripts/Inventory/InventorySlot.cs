using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Image iconImage;
    public Image slotBackground;

    ItemInstance _item;
    Canvas       _canvas;
    float        _lastClickTime;

    void Awake()
    {
        _canvas = GetComponentInParent<Canvas>();
        if (iconImage != null) iconImage.enabled = false;
    }

    public void SetItem(ItemInstance item)
    {
        _item = item;
        if (iconImage == null) return;
        if (item != null)
        {
            iconImage.sprite  = item.data.icon;
            iconImage.enabled = true;
            if (slotBackground != null)
                slotBackground.color = item.data.TierColor() * new Color(1, 1, 1, 0.3f);
        }
        else
        {
            iconImage.sprite  = null;
            iconImage.enabled = false;
            if (slotBackground != null)
                slotBackground.color = new Color(1, 1, 1, 0f);
        }
    }

    public void OnPointerDown(PointerEventData e)
    {
        if (_item == null) return;
        if (Time.unscaledTime - _lastClickTime < 0.3f)
            InventoryManager.Instance.Equip(_item);
        _lastClickTime = Time.unscaledTime;
    }

    public void OnPointerEnter(PointerEventData e) => ItemTooltip.Instance?.Show(_item);
    public void OnPointerExit(PointerEventData e)  => ItemTooltip.Instance?.Hide();

    public void OnBeginDrag(PointerEventData e)
    {
        if (_item == null) { e.pointerDrag = null; return; }
        ItemDrag.Begin(_item.data, this, _canvas, e);
        iconImage.enabled = false;
    }

    public void OnDrag(PointerEventData e) => ItemDrag.Move(e);

    public void OnEndDrag(PointerEventData e)
    {
        var results = new List<RaycastResult>();
        var pointerData = new PointerEventData(EventSystem.current)
        {
            position = e.position
        };
        EventSystem.current.RaycastAll(pointerData, results);

        Debug.Log($"EndDrag raycast hits: {results.Count}");
        foreach (var r in results)
            Debug.Log($"  hit: {r.gameObject.name}");

        foreach (var result in results)
        {
            var equipSlot = result.gameObject.GetComponentInParent<EquipmentSlot>();
            if (equipSlot != null && _item != null && _item.data.itemType == equipSlot.SlotType)
            {
                InventoryManager.Instance.Equip(_item);
                ItemDrag.End();
                return;
            }
        }

        ItemDrag.End();
        if (_item != null) iconImage.enabled = true;
    }

    public void OnDrop(PointerEventData e)
    {
        if (ItemDrag.Item == null) return;
        if (ItemDrag.Source is EquipmentSlot eq)
            InventoryManager.Instance.Unequip(eq.SlotType);
    }
}
