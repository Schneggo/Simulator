using UnityEngine;

public class ItemPickupHandler : TapInteractable
{
    [SerializeField] private ItemSO item;
    [SerializeField] private int quantity;

    public string InteractionText => $"[F] Pick up x{quantity} {item.Name}";

    public override void Interact()
    {
        
    }
}
