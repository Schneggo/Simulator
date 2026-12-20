using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class InventorySlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler 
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

    public void Set(ItemSO newItem, int quantity)
    {
        item = quantity > 0 ? newItem : null;
        quantity = item == null ? 0 : quantity;
        SlotChanged?.Invoke(this, EventArgs.Empty);
    }

    public void RemoveItem(ItemSO itemToRemove, int quantity)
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

        DragGhost.Instance.Show(item.Sprite, eventData.position);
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
}
