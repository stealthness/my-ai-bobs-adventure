using _Scripts.Managers;
using UnityEngine;

namespace _Scripts.Rooms
{
    /// <summary>Loads the starting room and updates the room display.</summary>
    [RequireComponent(typeof(RoomBuilder))]
    public class RoomManager : MonoBehaviour
    {
        [SerializeField] private RoomDefinitionScriptableObject startingRoom;
        [SerializeField] private GameUIManager gameUI;

        public Room CurrentRoom { get; private set; }

        private void Start()
        {
            if (startingRoom == null || startingRoom.RoomPrefab == null ||
                string.IsNullOrWhiteSpace(startingRoom.RoomName) || gameUI == null)
            {
                Debug.LogError("RoomManager requires a starting room with a name and prefab, and a GameUIManager.", this);
                return;
            }

            CurrentRoom = GetComponent<RoomBuilder>().Build(startingRoom);
            gameUI.UpdateRoomName(startingRoom.RoomName);
        }
    }
}