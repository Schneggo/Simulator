using System;
using UnityEngine;

public class EquipmentController : MonoBehaviour
{
    public event EventHandler<WeaponSO> WeaponChanged;

    private PlayerInput input;
    private EquipmentUI ui;

    [SerializeField] public WeaponSlot WeaponSlot1;
    [SerializeField] private WeaponSlot WeaponSlot2;

    [SerializeField] private Transform weaponHolder;

    private WeaponSlot currentSelectedSlot;

    public GameObject currentWeapon;
    public WeaponSO currentWeaponSO;

    private void Start()
    {
        input = GetComponent<PlayerInput>();
        ui = GetComponent<EquipmentUI>();
        input.OnWeaponSlot1Performed += Input_OnWeaponSlot1Performed;
        input.OnWeaponSlot2Performed += Input_OnWeaponSlot2Performed;
    }
    private void Input_OnWeaponSlot1Performed(object sender, System.EventArgs e)
    {
        ProcessWeaponSwitch(WeaponSlot1);
        WeaponChanged?.Invoke(this, currentWeaponSO);
    }

    private void Input_OnWeaponSlot2Performed(object sender, System.EventArgs e)
    {
        ProcessWeaponSwitch(WeaponSlot2);
        WeaponChanged?.Invoke(this, currentWeaponSO);
    }


    public void EquipWeapon(WeaponSO weapon)
    {
        if (weapon == null)
            return;

        currentWeaponSO = weapon;
        currentWeapon = Instantiate(weapon.Prefab, weaponHolder);
    }

    private void UnequipWeapon()
    {
        if (currentWeapon == null)
            return;

        currentWeaponSO = null;
        Destroy(currentWeapon);
    }

    private void ProcessWeaponSwitch(WeaponSlot slot)
    {
        UnequipWeapon();
        EquipWeapon(slot.Item as WeaponSO);
    }
}
