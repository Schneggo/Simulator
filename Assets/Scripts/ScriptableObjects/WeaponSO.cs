using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]
public class WeaponSO : ItemSO
{
    public WeaponType Type;
    public int MaxAmmo;
    public int BaseMagazinSize;
    public int DamagePerShot;
    public int ReloadSpeed;
    public int ShotSpeed;
    public GameObject Prefab;
}
