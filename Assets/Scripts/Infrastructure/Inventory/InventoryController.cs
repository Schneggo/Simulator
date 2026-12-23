using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    private PlayerInput input;

    [SerializeField] private GameObject inventoryUI;

    [SerializeField] private int backpackSpace = 8;

    [SerializeField] private GameObject uiSlotPrefab;
    [SerializeField] private Transform uiSlotTransform;

    [SerializeField] private List<InventorySlot> inventorySlots = new List<InventorySlot>();

    [SerializeField] private List<WeaponSlot> weaponSlot = new List<WeaponSlot>();

    private bool isOpen;

    void Start()
    {
        input = GetComponent<PlayerInput>();
        input.OnInventoryPerformed += OnInventoryPerformed;

        CreateSlots();
        DisableInventory();
    }

    private void OnInventoryPerformed(object sender, System.EventArgs e)
    {
        if(!isOpen)
        {
            EnableInventory();
        }
        else
        {
            DisableInventory();
        }
    }

    private void CreateSlots()
    { 
        for(int i = 0; i < backpackSpace; i++)
        {
            var gameObject = Instantiate(uiSlotPrefab, uiSlotTransform);
            var slot = gameObject.GetComponent<InventorySlot>();
            slot.Init(this);

            inventorySlots.Add(slot);
        }

        foreach(var slot in weaponSlot)
        {
            slot.Init(this);
        }

        inventorySlots.AddRange(weaponSlot);
    }

    public void AddItem(ItemSO item, int quantity)
    {
        var firstSlot = inventorySlots.FirstOrDefault(w => w.Item == item);
        
        if(firstSlot == null)
        {
            var slot = inventorySlots.FirstOrDefault(w => w.Item == null);
            slot.AddItem(item, quantity);
        }
        else
        {
            firstSlot.AddItem(item, quantity);
        }

    }

    public void MoveItem(IInventorySlot from, IInventorySlot to)
    {
        if (!to.CanAccept(from.Item) || !from.CanAccept(to.Item))
            return;
            
        if (to.IsSameItem(from.Item))
        {
            var rest = to.AddItem(from.Item, from.Quantity);
            from.Set(from.Item, rest);
        }
        else
        {
            var tempItem = to.Item;
            var tempQty = to.Quantity;
            to.Set(from.Item, from.Quantity);
            from.Set(tempItem, tempQty);
        }
    }

    public void RemoveItem(ItemSO item)
    {

    }

    private void EnableInventory()
    {
        inventoryUI.SetActive(true);
        isOpen = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        input.DisableCamera();
    }

    private void DisableInventory()
    {
        inventoryUI.SetActive(false);
        isOpen = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        input.EnableCamera();
    }
}
