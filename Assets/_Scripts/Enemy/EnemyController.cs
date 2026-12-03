using _Scripts.player;
using UnityEngine;

namespace _Scripts.Enemy
{
    /// <summary>
    /// Abstract base class for enemy controllers. This class can be extended to implement specific enemy behaviors.
    /// </summary>
    [RequireComponent(typeof(EnemyMovement2D), typeof(Collider2D))]
    public abstract class EnemyController : MonoBehaviour
    {
        protected EnemyMovement2D Movement { get; private set; }

        protected virtual void Awake()
        {
            Movement = GetComponent<EnemyMovement2D>();
            if (!GetComponent<Collider2D>().isTrigger)
            {
                Debug.LogError("Enemy collider must be configured as a trigger.", this);
            }
        }

        protected void OnTriggerEnter2D(Collider2D other)
        {
            if (!isActiveAndEnabled || other.isTrigger)
            {
                return;
            }

            var playerHealth = other.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.LoseLife();
            }
        }
    }
}