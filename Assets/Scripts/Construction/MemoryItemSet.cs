using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "MemoryGame/Item Set")]
public class MemoryItemSet : ScriptableObject
{
    public List<MemoryItemData> Items;
}
