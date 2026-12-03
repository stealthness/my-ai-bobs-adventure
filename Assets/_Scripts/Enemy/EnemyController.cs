using _Scripts.Core;
using UnityEngine;

namespace _Scripts.Enemy
{
    /// <summary>
    /// Abstract base class for enemy controllers. This class can be extended to implement specific enemy behaviors.
    /// </summary>
    [RequireComponent(typeof(Movement2D))]
    public abstract class EnemyController : MonoBehaviour
    {
        
    }
}