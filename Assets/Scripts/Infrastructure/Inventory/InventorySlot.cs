using System;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class InventorySlot : MonoBehaviour
{
    public event EventHandler<EventArgs> ItemChanged;
    public event EventHandler<EventArgs> QuantityChanged;

    [SerializeField] private ItemSO item;
    [SerializeField] private int quantity;

    public ItemSO Item => item;

    public bool IsEmpty => item == null;

    public int Quantuty => quantity;

    public bool IsSameItem(ItemSO newItem) => item == newItem;

    public int AddItem(ItemSO itemToAdd, int quantityToAdd)
    {
        if (quantity <= 0)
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

    public void RemoveItem(ItemSO itemToRemove, int quantity)
    {

    }

    private int ProcessNewItem(ItemSO itemToAdd, int quantityToAdd)
    {
        item = itemToAdd;
        ItemChanged?.Invoke(this, EventArgs.Empty);

        return ProcessAddQuantity(itemToAdd, quantityToAdd);
    }

    private int ProcessAddQuantity(ItemSO itemSO, int quantityToAdd)
    {
        var newQuantity = (quantity + quantityToAdd);

        if(newQuantity > itemSO.MaxStackAmount)
        {
            var diff = newQuantity - itemSO.MaxStackAmount;

            quantity = itemSO.MaxStackAmount;
            QuantityChanged?.Invoke(this, EventArgs.Empty);
            return diff;
        }
        else
        {
            quantity = newQuantity;
            QuantityChanged?.Invoke(this, EventArgs.Empty);
            return 0;
        }
    }
}
