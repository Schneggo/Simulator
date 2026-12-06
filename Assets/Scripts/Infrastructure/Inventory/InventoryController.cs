using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    private PlayerInput input;

    [SerializeField] private GameObject inventoryUI;

    [SerializeField] private int backpackSpace = 16;

    [SerializeField] private GameObject uiSlotPrefab;
    [SerializeField] private Transform uiSlotTransform;

    [SerializeField] private List<InventorySlot> inventorySlots = new List<InventorySlot>();

    private bool isOpen;

    void Start()
    {
        input = GetComponent<PlayerInput>();
        input.OnInventoryPerformed += OnInventoryPerformed;

        CreateSlots();
    }

    private void OnInventoryPerformed(object sender, System.EventArgs e)
    {
        if(!isOpen)
        {
            inventoryUI.SetActive(true);
            isOpen = true;
        }
        else
        {
            inventoryUI.SetActive(false);
            isOpen = false;
        }
    }

    private void CreateSlots()
    { 
        for(int i = 0; i < backpackSpace; i++)
        {
            var slot = Instantiate(uiSlotPrefab, uiSlotTransform);
            inventorySlots.Add(slot.GetComponent<InventorySlot>());
        }
    }

    public void AddItem(ItemSO item)
    {

    }

    public void RemoveItem(ItemSO item)
    {

    }
}
