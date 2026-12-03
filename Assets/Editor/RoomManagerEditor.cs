using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Scripts.Rooms.Editor
{
    [CustomEditor(typeof(RoomManager))]
    [InitializeOnLoad]
    public class RoomManagerEditor : UnityEditor.Editor
    {
        static RoomManagerEditor()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var manager = (RoomManager)target;
            var definition = serializedObject.FindProperty("startingRoom").objectReferenceValue
                as RoomDefinitionScriptableObject;

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(
                "The preview is temporary. Edit the room prefab to save layout changes. " +
                "The preview is removed before Play mode.",
                MessageType.Info);

            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode ||
                                               !manager.gameObject.scene.IsValid()))
            {
                using (new EditorGUI.DisabledScope(definition == null || definition.RoomPrefab == null))
                {
                    if (GUILayout.Button("Load Room Preview"))
                    {
                        LoadPreview(manager.gameObject.scene, definition);
                    }

                    if (GUILayout.Button("Edit Room Prefab"))
                    {
                        AssetDatabase.OpenAsset(definition.RoomPrefab.gameObject);
                    }
                }

                if (GUILayout.Button("Clear Room Preview"))
                {
                    ClearPreviews(manager.gameObject.scene);
                }
            }
        }

        private static void LoadPreview(Scene scene, RoomDefinitionScriptableObject definition)
        {
            ClearPreviews(scene);
            var instance = PrefabUtility.InstantiatePrefab(definition.RoomPrefab.gameObject, scene) as GameObject;
            if (instance == null)
            {
                Debug.LogError("Could not instantiate the room preview.", definition);
                return;
            }

            instance.name = definition.RoomName + " (Preview)";
            instance.hideFlags = HideFlags.DontSaveInEditor;
            var marker = instance.AddComponent<RoomPreviewMarker>();
            marker.hideFlags = HideFlags.HideInInspector | HideFlags.DontSaveInEditor;
            SceneView.RepaintAll();
        }

        private static void ClearPreviews(Scene scene)
        {
            foreach (RoomPreviewMarker marker in Resources.FindObjectsOfTypeAll<RoomPreviewMarker>())
            {
                if (marker.gameObject.scene == scene)
                {
                    DestroyImmediate(marker.gameObject);
                }
            }

            SceneView.RepaintAll();
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingEditMode)
            {
                return;
            }

            foreach (RoomPreviewMarker marker in Resources.FindObjectsOfTypeAll<RoomPreviewMarker>())
            {
                if (marker.gameObject.scene.IsValid())
                {
                    DestroyImmediate(marker.gameObject);
                }
            }
        }
    }
}
