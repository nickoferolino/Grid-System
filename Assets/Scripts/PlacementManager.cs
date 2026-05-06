using System.Collections.Generic;
using UnityEngine;

public class PlacementManager : MonoBehaviour
{
    public GridSystem grid;
    public PlacementShape currentShape;

    public GameObject previewPrefab;
    private GameObject previewObj;
  

    private int rotation = 0;

    void Start()
    {
        previewObj = Instantiate(previewPrefab);
    }

    void Update()
    {
        HandleRotation();
        HandlePlacement();
        UpdatePreview();
    }

    void HandleRotation()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            rotation++;
        }
    }

    void HandlePlacement()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2Int baseCell = GetMouseCell();
            var cells = GetTransformedCells(baseCell);

            if (CanPlace(cells))
            {
                PlaceShape(baseCell, cells);
            }
        }
    }

    void PlaceShape(Vector2Int baseCell, List<Vector2Int> cells)
    {
        // ?? Get center offset from shape
        Vector2 offset = currentShape.GetCenterOffset();

        // Rotate offset
        Vector2Int rotatedOffset = GridUtils.Rotate(
            new Vector2Int(Mathf.RoundToInt(offset.x), Mathf.RoundToInt(offset.y)),
            rotation
        );

        // Compute world position
        Vector3 worldPos = grid.CellToWorld(baseCell + rotatedOffset);

        // Spawn object
        GameObject obj = Instantiate(
            currentShape.prefab,
            worldPos,
            Quaternion.Euler(0, rotation * 90, 0)
        );

        // Register cells
        grid.PlaceObject(cells, obj);
    }

    void UpdatePreview()
    {
        Vector2Int baseCell = GetMouseCell();
        var cells = GetTransformedCells(baseCell);

        bool valid = CanPlace(cells);

        UpdatePreviewVisual(cells, valid);
    }

    Vector2Int GetMouseCell()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            return grid.WorldToCell(hit.point);
        }

        return Vector2Int.zero;
    }

    List<Vector2Int> GetTransformedCells(Vector2Int baseCell)
    {
        List<Vector2Int> result = new List<Vector2Int>();

        foreach (var cell in currentShape.cells)
        {
            var rotated = GridUtils.Rotate(cell, rotation);
            result.Add(baseCell + rotated);
        }

        return result;
    }

    bool CanPlace(List<Vector2Int> cells)
    {
        foreach (var c in cells)
        {
            if (grid.IsCellOccupied(c))
                return false;
        }
        return true;
    }
    void UpdatePreviewVisual(List<Vector2Int> cells, bool valid)
    {
        foreach (Transform child in previewObj.transform)
            Destroy(child.gameObject);

        foreach (var cell in cells)
        {
            Vector3 pos = grid.CellToWorld(cell);

            GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Quad);
            tile.transform.position = pos + Vector3.up * 0.01f;
            tile.transform.rotation = Quaternion.Euler(90, 0, 0);
            tile.transform.localScale = Vector3.one * grid.CellSize;

            var renderer = tile.GetComponent<Renderer>();
            renderer.material.color = valid ? Color.green : Color.red;

            tile.transform.SetParent(previewObj.transform);
        }
    }
}