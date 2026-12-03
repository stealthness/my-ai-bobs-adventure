using UnityEngine;

namespace _Scripts.Rooms
{
    /// <summary>
    /// A class that represent the room in the game.
    /// </summary>
    public class Room : MonoBehaviour
    {
        [SerializeField] private RoomDefinitionScriptableObject roomDefinitionScriptableObjectObj;
        [SerializeField] private string roomName;
        private Vector3 _respawnPosition;
    }
}