using UnityEngine;

public class MazeGenerator : MonoBehaviour {

    public int width=10;
    public int height=10;
    MazeCell[,] grid; 

    public float cellSize = 5.85f;
    public GameObject floorPrefab;
    public GameObject wallPrefab;


    void Start() {
        CreateGrid();
        BuildMaze();
        
    }


    void CreateGrid() {
        grid = new MazeCell[width,height];
        for (int x = 0; x < width; x++) {
            for (int y = 0; y < height; y++) {
                grid[x,y] = new MazeCell();
            }
        }
    }

    void DigMaze() {
            
    }

    void BuildMaze() {
        for (int x = 0; x < width; x++) {
            for (int y =0; y < height; y++) {
                Vector3 pos = new Vector3(x * cellSize , 0 , y * cellSize);
                Instantiate(floorPrefab, pos, Quaternion.identity, transform);
                float half = cellSize/2;
                if (grid[x,y].leftWall) {
                    Instantiate(wallPrefab, pos + new Vector3(-half,0,0), Quaternion.identity, transform);
                }
                if (grid[x,y].rightWall) {
                    Instantiate(wallPrefab, pos + new Vector3(half,0,0), Quaternion.identity, transform);
                }  
                if (grid[x,y].frontWall) {
                    Instantiate(wallPrefab, pos + new Vector3(0,0,half), Quaternion.Euler(0,-90,0), transform);
                }  
                if (grid[x,y].backWall) {
                    Instantiate(wallPrefab, pos + new Vector3(0,0,-half), Quaternion.Euler(0,90,0), transform);
                }
             }
         }
    }
} 