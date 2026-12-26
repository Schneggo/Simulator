using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class WeaponSlot : InventorySlot
{
    public override bool CanAccept(ItemSO newItem)
    {
        return newItem == null || newItem is WeaponSO;
    }
}
