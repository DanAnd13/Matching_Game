using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridLayout3D : MonoBehaviour
{
    public void Arrange(List<Transform> items, GridLayoutConfig config)
    {
        int columns = config.AutoColumns
            ? Mathf.CeilToInt(Mathf.Sqrt(items.Count))
            : config.Columns;

        for (int i = 0; i < items.Count; i++)
        {
            int row = i / columns;
            int col = i % columns;

            Vector3 localPos = CalculatePosition(row, col, config);
            items[i].localPosition = localPos;
        }

        if (config.CenterGrid)
            Center(items);
    }

    private Vector3 CalculatePosition(int row, int col, GridLayoutConfig config)
    {
        float x = col * config.SpacingX;
        float y = row * config.SpacingZ;
        float z = row * config.SpacingZ;

        switch (config.TypeOfVisualization)
        {
            case TypeOfVisualization.OnTable:
                return new Vector3(x, 0f, z);

            case TypeOfVisualization.Infront:
                return new Vector3(x, -y, 0f);

            default:
                return Vector3.zero;
        }
    }

    private void Center(List<Transform> elements)
    {
        Vector3 center = Vector3.zero;

        foreach (var t in elements)
        {
            center += t.localPosition;
        }

        center /= elements.Count;

        foreach (var t in elements)
        {
            t.localPosition -= center;
        }
    }
}
