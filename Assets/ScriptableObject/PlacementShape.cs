using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Grid/Placement Shape")]
public class PlacementShape : ScriptableObject
{
    public List<Vector2Int> cells;
    public GameObject prefab;

    // 🔥 Get center offset (important for proper placement)
    public Vector2 GetCenterOffset()
    {
        float minX = float.MaxValue;
        float minY = float.MaxValue;
        float maxX = float.MinValue;
        float maxY = float.MinValue;

        foreach (var c in cells)
        {
            if (c.x < minX) minX = c.x;
            if (c.y < minY) minY = c.y;
            if (c.x > maxX) maxX = c.x;
            if (c.y > maxY) maxY = c.y;
        }

        return new Vector2(
            (minX + maxX) / 2f,
            (minY + maxY) / 2f
        );
    }

}


public static class GridUtils
{
    public static Vector2Int Rotate(Vector2Int cell, int rotation)
    {
        switch (rotation % 4)
        {
            case 0: return cell;
            case 1: return new Vector2Int(-cell.y, cell.x);
            case 2: return new Vector2Int(-cell.x, -cell.y);
            case 3: return new Vector2Int(cell.y, -cell.x);
        }
        return cell;
    }
}