using UnityEngine;

public class PlacementManager : MonoBehaviour
{
    public GameObject objectToPlace;
    public float gridSize = 1f;

    private GridSystem gridSystem;
    private GhostController ghost;

    void Start()
    {
        gridSystem = new GridSystem();
        gridSystem.gridSize = gridSize;

        ghost = new GhostController();
        ghost.Create(objectToPlace);
    }

    void Update()
    {
        UpdateGhost();
        HandleInput();
    }

    void UpdateGhost()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 pos = gridSystem.GetSnappedPosition(hit.point);
            ghost.SetPosition(pos);

            if (gridSystem.IsOccupied(pos))
                ghost.SetColor(Color.red);
            else
                ghost.SetColor(Color.green);
        }
    }

    void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
            TryPlace();

        if (Input.GetMouseButtonDown(1))
            TryRemove();
    }

    void TryPlace()
    {
        Vector3 pos = ghost.GetPosition();

        if (!gridSystem.IsOccupied(pos))
        {
            Instantiate(objectToPlace, pos, Quaternion.identity);
            gridSystem.Occupy(pos);
        }
    }

    void TryRemove()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.CompareTag("Box"))
            {
                Vector3 pos = hit.collider.transform.position;
                Destroy(hit.collider.gameObject);
                gridSystem.Free(pos);
            }
        }
    }
}