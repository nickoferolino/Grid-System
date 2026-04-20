using System.Collections.Generic;
using UnityEngine;

public class GridSystem
{
    public float gridSize = 1f;
    private HashSet<Vector3> occupiedPositions = new HashSet<Vector3>();

    public Vector3 GetSnappedPosition(Vector3 worldPos)
    {
        return new Vector3(
            Mathf.Round(worldPos.x / gridSize) * gridSize,
            0,
            Mathf.Round(worldPos.z / gridSize) * gridSize
        );
    }

    public bool IsOccupied(Vector3 position)
    {
        return occupiedPositions.Contains(position);
    }

    public void Occupy(Vector3 position)
    {
        occupiedPositions.Add(position);
    }

    public void Free(Vector3 position)
    {
        occupiedPositions.Remove(position);
    }
}