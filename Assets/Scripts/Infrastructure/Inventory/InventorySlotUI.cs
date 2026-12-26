using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    private InventorySlot inventorySlot;

    [SerializeField] private Image itemImage;
    [SerializeField] private TMP_Text itemQuantityText;

    [SerializeField] private GameObject itemQuantityTextHolder;

    private void Start()
    {
        inventorySlot = GetComponent<InventorySlot>();
        inventorySlot.SlotChanged += InventorySlot_SlotChanged;

        SetActive(IsItemSet);
    }

    private void InventorySlot_SlotChanged(object sender, System.EventArgs e)
    {
        if (IsItemSet)
        {
            itemImage.sprite = inventorySlot.Item.Sprite;
            itemQuantityText.text = GetQuantityString(inventorySlot.Quantity);
        }
        else
        {
            itemImage.sprite = null;
            itemQuantityText.text = string.Empty;
        }
        
        SetActive(IsItemSet);
    }

    public void OnDestroy()
    {
        inventorySlot.SlotChanged -= InventorySlot_SlotChanged;
    }

    private string GetQuantityString(int quantity)
    {
        return string.Format("x{0}", quantity);
    }

    private bool IsItemSet => inventorySlot.Item != null;

    private void SetActive(bool state)
    {
        itemImage.gameObject.SetActive(state);
        itemQuantityTextHolder.SetActive(state);
    }
}
