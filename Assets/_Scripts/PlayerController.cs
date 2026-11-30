using UnityEngine;
using UnityEngine.InputSystem;

namespace _Scripts
{
    [RequireComponent(typeof(PlayerInput), typeof(PlayerMovement))]
    public class PlayerController : MonoBehaviour
    {
        private PlayerMovement movement;

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
        }

        private void OnMove(InputValue value)
        {
            if (isActiveAndEnabled)
            {
                movement.SetHorizontalInput(value.Get<Vector2>().x);
            }
        }

        private void OnDisable()
        {
            movement.SetHorizontalInput(0f);
        }
    }
}
