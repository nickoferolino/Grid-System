using System.Collections.Generic;
using UnityEngine;

public class GridSystem : MonoBehaviour
{
    public float CellSize { get; private set; } = 1f;

    private Dictionary<Vector2Int, GameObject> placedObjects = new Dictionary<Vector2Int, GameObject>();

    public Vector2Int WorldToCell(Vector3 worldPos)
    {
        int x = Mathf.FloorToInt(worldPos.x / CellSize);
        int z = Mathf.FloorToInt(worldPos.z / CellSize);
        return new Vector2Int(x, z);
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        return new Vector3(
            cell.x * CellSize + CellSize * 0.5f,
            0f,
            cell.y * CellSize + CellSize * 0.5f
        );
    }

    public void PlaceObject(List<Vector2Int> cells, GameObject obj)
    {
        foreach (var c in cells)
        {
            placedObjects[c] = obj;
        }
    }

    public bool IsCellOccupied(Vector2Int cell)
    {
        return placedObjects.ContainsKey(cell);
    }
}