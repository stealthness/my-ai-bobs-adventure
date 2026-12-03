using UnityEngine;

namespace _Scripts.Rooms
{
     /// <summary>
     /// A scriptable object that defines the properties of a room.
     ///  It will contain information:
     /// + The room name
     /// + The layout of the room
     /// + The enemies in the room
     /// + The collectibles in the room
     /// + actionable objects in the room
     /// + Entry and exit points in the room
     /// </summary>
    [CreateAssetMenu(fileName = "Rooms", menuName = "RoomsScriptableObjects", order = 0)]
    public class RoomDefinitionScriptableObject : ScriptableObject
    {
        
    }
}