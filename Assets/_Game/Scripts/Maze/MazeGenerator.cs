using UnityEngine;
using System.Collections.Generic;

public class MazeGenerator : MonoBehaviour {

    public int width=10;
    public int height=10;
    public float roofHeight= 5.8f;
    MazeCell[,] grid; 

    public float cellSize = 5.85f;
    public GameObject floorPrefab;
    public GameObject wallPrefab;
    public GameObject roofPrefab;


    void Start() {
        CreateGrid();
        DigMaze();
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
        Stack<Vector2Int> stack = new Stack<Vector2Int>();

        grid[0,0].isVisited = true;
        stack.Push(new Vector2Int(0,0));

        while (stack.Count > 0 ) {
            Vector2Int current = stack.Peek();
            int x = current.x;
            int y = current.y;

            List<Vector2Int> neighbors = new List<Vector2Int>();

            if(x + 1 < width && !grid[x + 1, y].isVisited) {
                neighbors.Add(new Vector2Int(x + 1, y));
            }
            if(x - 1 >= 0 && !grid[x - 1, y].isVisited) {
                neighbors.Add(new Vector2Int(x - 1, y));
            }
            if(y + 1 < height && !grid[x, y + 1].isVisited) {
                neighbors.Add(new Vector2Int(x, y + 1));
            }
            if(y - 1 >= 0  && !grid[x, y - 1].isVisited) {
                neighbors.Add(new Vector2Int(x, y - 1));
            }

            if(neighbors.Count > 0) {
                Vector2Int next = neighbors[Random.Range(0, neighbors.Count)];
                if(next.x == x + 1) {
                    grid[x,y].rightWall = false; // delete my wall
                    grid[next.x, next.y].leftWall = false; // delete my neighbors wall
                }
                if(next.x == x - 1) {
                    grid[x,y].leftWall = false;
                    grid[next.x , next.y].rightWall = false;
                }
                if(next.y == y + 1) {
                    grid[x,y].frontWall = false;
                    grid[next.x, next.y].backWall = false;
                }
                if(next.y == y -1) {
                    grid[x,y].backWall = false;
                    grid[next.x, next.y].frontWall = false;
                }
                grid[next.x, next.y].isVisited = true;
                stack.Push(next);
            } else {
                stack.Pop();
            }
        }
    }

    void BuildMaze() {
        for (int x = 0; x < width; x++) {
            for (int y =0; y < height; y++) {
                Vector3 pos = new Vector3(x * cellSize , 0 , y * cellSize);
                Instantiate(floorPrefab, pos, Quaternion.identity, transform);
                Instantiate(roofPrefab, pos + new Vector3(0, roofHeight, 0), Quaternion.identity, transform);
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