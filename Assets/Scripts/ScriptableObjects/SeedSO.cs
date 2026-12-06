using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "Seed", menuName = "Scriptable Objects/Seed")]
public class SeedSO : ItemSO
{
    [Required] public PlantSO Plant;
}
