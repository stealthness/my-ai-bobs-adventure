using UnityEngine;

namespace _Scripts.Rooms
{
    /// <summary>Instantiates an authored room prefab.</summary>
    public class RoomBuilder : MonoBehaviour
    {
        public Room Build(RoomDefinitionScriptableObject definition)
        {
            if (definition == null || definition.RoomPrefab == null)
            {
                Debug.LogError("Cannot build a room without a definition and room prefab.", this);
                return null;
            }

            return Instantiate(definition.RoomPrefab);
        }
    }
}
