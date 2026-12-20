using UnityEngine;

public class InteractionContext
{
    public Transform Player { get; }
    public InventoryController Inventory { get; }

    public InteractionContext(Transform player, InventoryController inventory)
    {
        this.Player = player;
        this.Inventory = inventory;  
    }
}
