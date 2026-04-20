using UnityEngine;

public class GhostController
{
    private GameObject ghostObject;

    public void Create(GameObject prefab)
    {
        if (ghostObject != null)
        {
            GameObject.Destroy(ghostObject);
        }
            
        ghostObject = GameObject.Instantiate(prefab);
        ghostObject.GetComponent<Collider>().enabled = false;

        SetTransparency(0.5f);
    }

    public void SetPosition(Vector3 position)
    {
        ghostObject.transform.position = position;
    }

    public void SetColor(Color color)
    {
        foreach (Renderer r in ghostObject.GetComponentsInChildren<Renderer>())
        {
            Color c = r.material.color;
            c.a = 0.5f;
            r.material.color = color;
        }
    }

    void SetTransparency(float alpha)
    {
        foreach (Renderer r in ghostObject.GetComponentsInChildren<Renderer>())
        {
            Color c = r.material.color;
            c.a = alpha;
            r.material.color = c;
        }
    }

    public Vector3 GetPosition()
    {
        return ghostObject.transform.position;
    }
}