using UnityEngine.EventSystems;

public interface IInventorySlot : IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    public ItemSO Item { get; }
    public int Quantity { get; }
    public bool IsEmpty { get; }

    public int AddItem(ItemSO newItem, int newQuantity);
    public void RemoveItem(ItemSO itemToRemove, int quantityToRemove);
    public bool IsSameItem(ItemSO newItem);
    public void Set(ItemSO newItem, int newQuantity);
    public bool CanAccept(ItemSO newItem);
}
