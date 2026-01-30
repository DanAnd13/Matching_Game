using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "MemoryGame/Item Data")]
public class MemoryItemData : ScriptableObject
{
    public int Id;                 
    public GameObject ObjectPicture;            
    public GameObject ObjectPrefab;      
}
