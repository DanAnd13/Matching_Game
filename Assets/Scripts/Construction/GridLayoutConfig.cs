using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "MemoryGame/Layout/Grid Layout Config")]
public class GridLayoutConfig : ScriptableObject
{
    [Header("Grid Size")]
    public int Columns = 4;
    public bool AutoColumns = true;

    [Header("Gameplay")]
    public int UniqueElementsCount = 8;
    public int GroupSize = 2;
    public float TimeBeforeHideObjects = 4f;
    public TypeOfVisualization TypeOfVisualization;
    public TypeOfContainer TypeOfObjects;

    [Header("Spacing")]
    public float SpacingX = 0.25f;
    public float SpacingZ = 0.25f;

    [Header("Alignment")]
    public float DistanceFromPlayer = 2.5f;
    public bool CenterGrid = true;

    [Header("Scale")]
    public Vector3 ElementScale = Vector3.one;
}