using UnityEngine;

public class MazeGenerator : MonoBehaviour {

    public int width=10;
    public int height=10;
    MazeCell[,] grid; 

    public float cellSize = 5.85f;
    public GameObject floorPrefab;


    void Start() {
        grid = new MazeCell[width,height];
        for (int x = 0; x < width; x++) {
            for (int y = 0; y < height; y++) {
                grid[x,y] = new MazeCell();
                Vector3 pos = new Vector3(x * cellSize , 0 , y * cellSize);
                Instantiate(floorPrefab, pos, Quaternion.identity, transform);
            }
        }
    }
} 