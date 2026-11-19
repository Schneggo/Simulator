using Sirenix.OdinInspector;
using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class ItemSO : ScriptableObject
{

    [PreviewField(50, ObjectFieldAlignment.Left)]
    public Image Icon;
    public string Name;
    public int Value;
    public float BuybackValueRate;
}
