using TMPro;
using UnityEngine;

public class EquipmentUI : MonoBehaviour
{
    [SerializeField] private GameObject canvas;

    [SerializeField] private TMP_Text ammoText;

    private EquipmentController controller;

    private void Start()
    {
        canvas.SetActive(false);
        controller = GetComponent<EquipmentController>();

        controller.WeaponChanged += Controller_WeaponChanged;
    }

    private void Controller_WeaponChanged(object sender, WeaponSO e)
    {
        if(e == null)
        {
            SetInactive();
        }
        else
        {
            SetActive();
        }
    }

    public void SetActive()
    {
        canvas.SetActive(true);
    }

    public void SetInactive()
    {
        canvas.SetActive(false);
    }

    private void SetAmmo()
    { 
        
    }
}
