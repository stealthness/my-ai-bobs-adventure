using UnityEngine;

namespace _Scripts.Rooms
{
    /// <summary>
    /// The room manager is responsible for managing the rooms in the game. It keeps track of the current room,
    /// loads new rooms, and handles transitions between rooms. It also manages the player's position when entering and
    /// exiting rooms. The RoomManager uses RoomBuilder to build a room based on a RoomDefinitionScriptableObject.
    /// </summary>
    public class RoomManager
    {
        [SerializeField] private Room[] _rooms;
        private Room _currentRoom;
    }
}