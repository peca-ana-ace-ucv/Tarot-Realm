using System.Collections.Generic;
using UnityEngine;

public static class MazeUtils
{
    public static int[,] GenerateMaze(int width, int height)
    {
        int[,] maze = new int[width, height];

        // Initialize all cells as walls
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                maze[x, y] = 0;

        // Start from a random cell
        Vector2Int start = new Vector2Int(1, 1);
        maze[start.x, start.y] = 1;

        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        stack.Push(start);

        Vector2Int[] directions = {
            Vector2Int.up * 2,
            Vector2Int.right * 2,
            Vector2Int.down * 2,
            Vector2Int.left * 2
        };

        while (stack.Count > 0)
        {
            Vector2Int current = stack.Pop();
            List<Vector2Int> neighbors = new List<Vector2Int>();

            foreach (var dir in directions)
            {
                Vector2Int neighbor = current + dir;
                if (IsInBounds(neighbor, width, height) && maze[neighbor.x, neighbor.y] == 0)
                {
                    neighbors.Add(neighbor);
                }
            }

            if (neighbors.Count > 0)
            {
                stack.Push(current);
                Vector2Int chosen = neighbors[Random.Range(0, neighbors.Count)];
                Vector2Int between = current + (chosen - current) / 2;

                maze[between.x, between.y] = 1;
                maze[chosen.x, chosen.y] = 1;
                stack.Push(chosen);
            }
        }

        return maze;
    }

    private static bool IsInBounds(Vector2Int pos, int width, int height)
    {
        return pos.x > 0 && pos.x < width && pos.y > 0 && pos.y < height;
    }
}
