using UnityEngine;
using UnityEditor;

public class MazeGeneratorWindow : EditorWindow
{
    GameObject mazeParent;
    MazeGenerator generator;

    [MenuItem("Tools/Maze Generator")]
    public static void ShowWindow()
    {
        GetWindow<MazeGeneratorWindow>("Maze Generator");
    }

    void OnGUI()
    {
        GUILayout.Label("Maze Generator", EditorStyles.boldLabel);

        mazeParent = (GameObject)EditorGUILayout.ObjectField("Maze Root Object", mazeParent, typeof(GameObject), true);

        if (mazeParent != null)
        {
            if (generator == null || generator.gameObject != mazeParent)
            {
                generator = mazeParent.GetComponent<MazeGenerator>();
                if (generator == null)
                    generator = mazeParent.AddComponent<MazeGenerator>();
            }

            generator.width = EditorGUILayout.IntField("Width (odd)", generator.width);
            generator.height = EditorGUILayout.IntField("Height (odd)", generator.height);
            generator.cellSize = EditorGUILayout.FloatField("Cell Size", generator.cellSize);
            generator.wallHeight = EditorGUILayout.FloatField("Wall Height", generator.wallHeight);
            generator.wallThickness = EditorGUILayout.FloatField("Wall Thickness", generator.wallThickness);

            generator.wallPrefab = (GameObject)EditorGUILayout.ObjectField("Wall Prefab", generator.wallPrefab, typeof(GameObject), false);
            generator.entrancePrefab = (GameObject)EditorGUILayout.ObjectField("Entrance Prefab", generator.entrancePrefab, typeof(GameObject), false);
            generator.exitPrefab = (GameObject)EditorGUILayout.ObjectField("Exit Prefab", generator.exitPrefab, typeof(GameObject), false);

            GUILayout.Space(10);

            generator.includeRooms = EditorGUILayout.Toggle("Include Puzzle Rooms", generator.includeRooms);
            if (generator.includeRooms)
            {
                generator.roomCount = EditorGUILayout.IntSlider("Room Count", generator.roomCount, 1, 10);
                EditorGUILayout.HelpBox("Each room is 10x10 cells.", MessageType.Info);
            }

            GUILayout.Space(10);

            if (GUILayout.Button("Generate Maze"))
            {
                generator.Generate();
            }

            if (GUILayout.Button("Clear Maze"))
            {
                Undo.RegisterFullObjectHierarchyUndo(generator.gameObject, "Clear Maze");
                foreach (Transform child in generator.transform)
                {
                    DestroyImmediate(child.gameObject);
                }
            }
        }
        else
        {
            EditorGUILayout.HelpBox("Please assign a GameObject as the maze root.", MessageType.Info);
        }
    }
}
