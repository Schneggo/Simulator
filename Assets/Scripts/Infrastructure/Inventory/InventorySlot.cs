using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IInventorySlot
{
    public event EventHandler<EventArgs> SlotChanged;

    private InventoryController controller;

    public void Init(InventoryController controller)
    {
        this.controller = controller;
    }

    [SerializeField] private ItemSO item;
    [SerializeField] private int quantity;

    public ItemSO Item => item;

    public bool IsEmpty => item == null;

    public int Quantity => quantity;

    public bool IsSameItem(ItemSO newItem) => item == newItem;

    public int AddItem(ItemSO itemToAdd, int quantityToAdd)
    {
        if (quantityToAdd <= 0)
            return 0;

        if(IsEmpty)
        {
            return ProcessNewItem(itemToAdd, quantityToAdd);
        }

        if (IsSameItem(itemToAdd))
        {
            return ProcessAddQuantity(itemToAdd, quantityToAdd);
        }
        else
        {
            return quantityToAdd;
        }
    }

    public void Set(ItemSO newItem, int newquantity)
    {
        item = newquantity > 0 ? newItem : null;
        quantity = item == null ? 0 : newquantity;
        SlotChanged?.Invoke(this, EventArgs.Empty);
    }

    public void RemoveItem(ItemSO itemToRemove, int quantityToRemove)
    {

    }

    private int ProcessNewItem(ItemSO itemToAdd, int quantityToAdd)
    {
        item = itemToAdd;
        SlotChanged?.Invoke(this, EventArgs.Empty);

        return ProcessAddQuantity(itemToAdd, quantityToAdd);
    }

    private int ProcessAddQuantity(ItemSO itemSO, int quantityToAdd)
    {
        var newQuantity = (quantity + quantityToAdd);

        if(newQuantity > itemSO.MaxStackAmount)
        {
            var diff = newQuantity - itemSO.MaxStackAmount;

            quantity = itemSO.MaxStackAmount;
            SlotChanged?.Invoke(this, EventArgs.Empty);
            return diff;
        }
        else
        {
            quantity = newQuantity;
            SlotChanged?.Invoke(this, EventArgs.Empty);
            return 0;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (IsEmpty)
            return;

        DragGhost.Instance.Show(item.Sprite, eventData.position, item);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!IsEmpty)
            DragGhost.Instance.Move(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        DragGhost.Instance.Hide();
    }

    public void OnDrop(PointerEventData eventData)
    {
        var source = eventData.pointerDrag ? eventData.pointerDrag.GetComponent<InventorySlot>() : null;

        if (source == null || source == this || source.IsEmpty)
            return;

        controller.MoveItem(source, this);
    }

    public virtual bool CanAccept(ItemSO newItem)
    {
        return true;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!eventData.dragging || eventData.pointerDrag == null) return;

        var source = eventData.pointerDrag.GetComponent<InventorySlot>();

        if (source == null || source.IsEmpty || source == this)
            DragGhost.Instance.ResetVisual();

        if (CanAccept(source.Item))
        {
            DragGhost.Instance.SetVisualApproved();
        }
        else if(!CanAccept(source.Item))
        {
            DragGhost.Instance.SetVisualDenied();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData.dragging)
            DragGhost.Instance.ResetVisual();
    }
}
