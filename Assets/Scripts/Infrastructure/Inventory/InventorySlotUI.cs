using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    private InventorySlot inventorySlot;

    [SerializeField] private Image itemImage;
    [SerializeField] private TMP_Text itemQuantityText;

    private void Start()
    {
        inventorySlot = GetComponent<InventorySlot>();
        inventorySlot.QuantityChanged += InventorySlot_QuantityChanged;
        inventorySlot.ItemChanged += InventorySlot_ItemChanged;

        SetActive(IsItemSet);
    }

    private void InventorySlot_ItemChanged(object sender, System.EventArgs e)
    {
        if(IsItemSet)
        {
            itemImage.sprite = inventorySlot.Item.Sprite;
        }
        else
        {
            itemImage.sprite = null;
        }

        SetActive(IsItemSet);
    }

    private void InventorySlot_QuantityChanged(object sender, System.EventArgs e)
    {
        if (IsItemSet)
        {
            itemQuantityText.text = GetQuantityString(inventorySlot.Quantuty);
        }
        else
        {
            itemQuantityText.text = string.Empty;
        }
    }

    public void OnDestroy()
    {
        inventorySlot.QuantityChanged -= InventorySlot_QuantityChanged;
        inventorySlot.ItemChanged -= InventorySlot_ItemChanged;
    }

    private string GetQuantityString(int quantity)
    {
        return string.Format("x{0}", quantity);
    }

    private bool IsItemSet => inventorySlot.Item != null;

    private void SetActive(bool state)
    {
        itemImage.gameObject.SetActive(state);
        itemQuantityText.gameObject.SetActive(state);
    }
}
