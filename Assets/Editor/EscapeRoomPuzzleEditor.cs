using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[CustomEditor(typeof(EscapeRoomPuzzle))]
public class EscapeRoomPuzzleEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        GUILayout.Space(8f);

        EscapeRoomPuzzle puzzle = (EscapeRoomPuzzle)target;
        if (GUILayout.Button("Build Gothic Room Preview"))
        {
            BuildPreview(puzzle);
        }

    }

    [MenuItem("Tools/Escape Room/Build Gothic Room Preview")]
    static void BuildRoomInOpenScenes()
    {
        EscapeRoomPuzzle[] puzzles = Object.FindObjectsByType<EscapeRoomPuzzle>(FindObjectsSortMode.None);
        foreach (EscapeRoomPuzzle puzzle in puzzles)
        {
            BuildPreview(puzzle);
        }
    }

    [MenuItem("Tools/Escape Room/Build Gothic Room Preview", true)]
    static bool CanBuildRoomInOpenScenes()
    {
        return !Application.isPlaying && Object.FindObjectsByType<EscapeRoomPuzzle>(FindObjectsSortMode.None).Length > 0;
    }

    static void BuildPreview(EscapeRoomPuzzle puzzle)
    {
        if (puzzle == null || Application.isPlaying) return;

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        puzzle.BuildPreview();
        EditorSceneManager.MarkSceneDirty(puzzle.gameObject.scene);
        AssetDatabase.SaveAssets();
        Undo.CollapseUndoOperations(undoGroup);
    }
}
