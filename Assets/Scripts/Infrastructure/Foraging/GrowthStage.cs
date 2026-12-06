using Sirenix.OdinInspector;
using System;
using UnityEngine;

[Serializable]
public class GrowthStage
{
    public string Name;
    [Range(0f, 1f)] public float StartsAt;
    [Required] public GameObject Prefab;
}
