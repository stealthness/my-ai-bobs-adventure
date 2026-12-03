using System.IO;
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
                if (GUILayout.Button("Create Blank New Room"))
                {
                    CreateRoom(manager, null);
                }

                using (new EditorGUI.DisabledScope(definition == null || definition.RoomPrefab == null))
                {
                    if (GUILayout.Button("Copy Starting Room"))
                    {
                        CreateRoom(manager, definition);
                    }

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

        private void CreateRoom(RoomManager manager, RoomDefinitionScriptableObject source)
        {
            string defaultName = source == null ? "New Room" : source.RoomName + " Copy";
            string definitionPath = EditorUtility.SaveFilePanelInProject(
                source == null ? "Create Blank Room" : "Copy Room",
                defaultName,
                "asset",
                "Choose a name and location for the new room definition.");
            if (string.IsNullOrEmpty(definitionPath))
            {
                return;
            }

            CreateRoomAtPath(manager, source, definitionPath);
        }

        private void CreateRoomAtPath(RoomManager manager, RoomDefinitionScriptableObject source, string definitionPath)
        {
            if (AssetDatabase.LoadMainAssetAtPath(definitionPath) != null || File.Exists(definitionPath))
            {
                Debug.LogError("A room definition already exists at: " + definitionPath);
                return;
            }

            string roomName = Path.GetFileNameWithoutExtension(definitionPath).Trim();
            if (string.IsNullOrEmpty(roomName))
            {
                Debug.LogError("A room name is required.");
                return;
            }

            string folder = Path.GetDirectoryName(definitionPath).Replace('\\', '/');
            string prefabPath = AssetDatabase.GenerateUniqueAssetPath(folder + "/" + roomName + ".prefab");
            GameObject prefab;
            if (source == null)
            {
                var roomObject = new GameObject(roomName);
                roomObject.AddComponent<Room>();
                prefab = PrefabUtility.SaveAsPrefabAsset(roomObject, prefabPath);
                DestroyImmediate(roomObject);
            }
            else
            {
                string sourcePath = AssetDatabase.GetAssetPath(source.RoomPrefab);
                if (!AssetDatabase.CopyAsset(sourcePath, prefabPath))
                {
                    Debug.LogError("Could not copy the room prefab: " + sourcePath, source);
                    return;
                }
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            }

            if (prefab == null || prefab.GetComponent<Room>() == null)
            {
                Debug.LogError("Could not create a room prefab with a Room component at: " + prefabPath);
                return;
            }

            var definition = source == null
                ? CreateInstance<RoomDefinitionScriptableObject>()
                : Instantiate(source);
            var definitionData = new SerializedObject(definition);
            definitionData.FindProperty("roomName").stringValue = roomName;
            definitionData.FindProperty("roomPrefab").objectReferenceValue = prefab.GetComponent<Room>();
            definitionData.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(definition, definitionPath);
            AssetDatabase.SaveAssets();

            serializedObject.Update();
            serializedObject.FindProperty("startingRoom").objectReferenceValue = definition;
            serializedObject.ApplyModifiedProperties();
            LoadPreview(manager.gameObject.scene, definition);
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
