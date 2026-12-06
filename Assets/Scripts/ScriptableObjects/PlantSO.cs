using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Plant", menuName = "Scriptable Objects/Plant")]
public class PlantSO : ScriptableObject
{
    public string Name;

    public string PlantType;

    public float GrowTime;

    [BoxGroup("Drops")]
    public List<ItemSO> ItemDrops = new List<ItemSO>();

    [BoxGroup("Growth")]
    public List<GrowthStage> Stages = new List<GrowthStage>();

    public int GetStageIndex(float progress)
    {
        for (int i = Stages.Count - 1; i > 0; i--)
            if (progress >= Stages[i].StartsAt)
                return i;

        return 0;
    }
}
