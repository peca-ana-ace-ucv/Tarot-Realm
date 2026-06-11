using UnityEngine;
using System.Collections.Generic;

public class MazeGenerator : MonoBehaviour
{
    public int width = 21;
    public int height = 21;
    public float cellSize = 4f;
    public float wallHeight = 3f;
    public float wallThickness = 0.5f;

    public GameObject wallPrefab;
    public GameObject entrancePrefab;
    public GameObject exitPrefab;

    public bool includeRooms = true;
    public int roomCount = 3;
    private const int roomSize = 10;

    private Vector3 mazeOrigin;

    public void Generate()
    {
        Clear();

        // Align maze base with ground surface
        GameObject ground = GameObject.FindGameObjectWithTag("Ground");
        float groundY = 0f;

        if (ground != null)
        {
            Collider groundCol = ground.GetComponent<Collider>();
            if (groundCol != null)
            {
                groundY = groundCol.bounds.max.y;
            }
            else
            {
                Debug.LogWarning("Ground found but has no Collider. Maze Y will be 0.");
            }
        }
        else
        {
            Debug.LogWarning("No GameObject tagged 'Ground' found. Maze Y will be 0.");
        }

        mazeOrigin = new Vector3(-width * cellSize / 2f, groundY, -height * cellSize / 2f);

        int[,] maze = GenerateMaze(width, height);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (maze[x, y] == 1) continue;

                Vector3 pos = mazeOrigin + new Vector3(x * cellSize, 0, y * cellSize);

                if (IsPath(maze, x, y + 1))
                    CreateWall(pos + new Vector3(0, 0, cellSize / 2), 0);
                if (IsPath(maze, x, y - 1))
                    CreateWall(pos + new Vector3(0, 0, -cellSize / 2), 0);
                if (IsPath(maze, x + 1, y))
                    CreateWall(pos + new Vector3(cellSize / 2, 0, 0), 90);
                if (IsPath(maze, x - 1, y))
                    CreateWall(pos + new Vector3(-cellSize / 2, 0, 0), 90);
            }
        }

        if (entrancePrefab)
        {
            Vector3 entry = mazeOrigin + new Vector3(1 * cellSize, 0, 1 * cellSize);
            Instantiate(entrancePrefab, entry, Quaternion.identity, transform);
        }

        if (exitPrefab)
        {
            Vector3 exit = mazeOrigin + new Vector3((width - 2) * cellSize, 0, (height - 2) * cellSize);
            Instantiate(exitPrefab, exit, Quaternion.identity, transform);
        }
    }

    void CreateWall(Vector3 pos, float yRot)
    {
        if (!wallPrefab) return;
        Vector3 wallPos = pos + new Vector3(0, wallHeight / 2f, 0); // lift to stand on ground
        GameObject w = Instantiate(wallPrefab, wallPos, Quaternion.Euler(0, yRot, 0), transform);
        w.transform.localScale = new Vector3(cellSize, wallHeight, wallThickness);
    }

    void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }

    bool IsPath(int[,] maze, int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height && maze[x, y] == 1;
    }

    int[,] GenerateMaze(int w, int h)
    {
        int[,] m = new int[w, h];
        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                m[x, y] = 0;

        if (includeRooms)
            AddRooms(m);

        RecursiveBacktrack(m, 1, 1);
        return m;
    }

    void AddRooms(int[,] maze)
    {
        int attempts = 100;
        int added = 0;
        System.Random rnd = new System.Random();

        while (added < roomCount && attempts-- > 0)
        {
            int rx = rnd.Next(1, width - roomSize - 1);
            int ry = rnd.Next(1, height - roomSize - 1);

            if (rx % 2 == 0) rx++;
            if (ry % 2 == 0) ry++;

            if (CanPlaceRoom(maze, rx, ry))
            {
                for (int x = 0; x < roomSize; x++)
                    for (int y = 0; y < roomSize; y++)
                        maze[rx + x, ry + y] = 1;

                added++;
            }
        }
    }

    bool CanPlaceRoom(int[,] maze, int startX, int startY)
    {
        for (int x = 0; x < roomSize; x++)
            for (int y = 0; y < roomSize; y++)
                if (startX + x >= width || startY + y >= height || maze[startX + x, startY + y] == 1)
                    return false;

        return true;
    }

    void RecursiveBacktrack(int[,] m, int x, int y)
    {
        if (m[x, y] == 1) return;
        m[x, y] = 1;

        int[][] dirs = new int[][] {
            new int[]{ 0, 2 }, new int[]{ 2, 0 }, new int[]{ 0, -2 }, new int[]{ -2, 0 }
        };
        Shuffle(dirs);

        foreach (var dir in dirs)
        {
            int nx = x + dir[0];
            int ny = y + dir[1];
            if (nx > 0 && nx < width - 1 && ny > 0 && ny < height - 1 && m[nx, ny] == 0)
            {
                m[x + dir[0] / 2, y + dir[1] / 2] = 1;
                RecursiveBacktrack(m, nx, ny);
            }
        }
    }

    void Shuffle<T>(T[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            int r = Random.Range(i, array.Length);
            T temp = array[i];
            array[i] = array[r];
            array[r] = temp;
        }
    }
}
