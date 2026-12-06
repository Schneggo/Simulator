using Sirenix.OdinInspector;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "NPCSO", menuName = "Scriptable Objects/NPC")]
public class NPCSO : ScriptableObject
{
    [BoxGroup("Base")]
    public string FirstName;

    [BoxGroup("Base")]
    public string LastName;

    [BoxGroup("Base")]
    public float Likeness;

    [BoxGroup("Items")]
    [SerializeReference]
    public List<ItemSO> Likes = new List<ItemSO>();

    [BoxGroup("Items")]
    [SerializeReference]
    public List<ItemSO> Dislikes = new List<ItemSO>();

    [BoxGroup("Items")]
    [SerializeReference]
    public List<ItemSO> Inventory = new List<ItemSO>();
}
