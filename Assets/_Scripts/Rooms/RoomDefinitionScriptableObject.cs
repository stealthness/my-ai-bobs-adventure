using UnityEngine;

namespace _Scripts.Rooms
{
    /// <summary>Defines the name and authored prefab of a room.</summary>
    [CreateAssetMenu(fileName = "RoomDefinition", menuName = "Rooms/Room Definition")]
    public class RoomDefinitionScriptableObject : ScriptableObject
    {
        [SerializeField] private string roomName;
        [SerializeField] private Room roomPrefab;

        public string RoomName => roomName;
        public Room RoomPrefab => roomPrefab;
    }
}