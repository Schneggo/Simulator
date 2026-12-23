using UnityEngine;

public class ItemPickupHandler : TapInteractable
{
    [SerializeField] private ItemSO item;
    [SerializeField] private int quantity;

    public new string InteractionText => $"[F] Pick up x{quantity} {item.Name}";

    public override void Interact(InteractionContext context)
    {
        context.Inventory.AddItem(item, quantity);
        Destroy(this.gameObject);
    }
}
