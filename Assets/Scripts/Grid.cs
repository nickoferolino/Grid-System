using UnityEngine;

public class Grid 
{
    private int width;
    private int height;
    private int[,] gridArray;


    public Grid(int width, int height)
    {
        this.width = width;
        this.height = height;
        gridArray = new int[width, height];

        Debug.Log("Grid created with width: " + width + " and height: " + height);

        for (int x = 0; x < gridArray.GetLength(0); x++)
        {
            for (int y = 0; y < gridArray.GetLength(1); y++)
            {
                Debug.Log("Grid cell at (" + x + ", " + y + ") initialized with value: " + gridArray[x, y]);
            }
        }
    }


}
