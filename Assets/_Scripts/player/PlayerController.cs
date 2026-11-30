using UnityEngine;
using UnityEngine.InputSystem;

namespace _Scripts.player
{
    [RequireComponent(typeof(PlayerInput), typeof(PlayerMovement))]
    public class PlayerController : MonoBehaviour
    {
        private PlayerMovement _movement;

        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
        }

        private void OnMove(InputValue value)
        {
            if (isActiveAndEnabled)
            {
                _movement.SetHorizontalInput(value.Get<Vector2>().x);
            }
        }

        private void OnJump(InputValue value)
        {
            if (isActiveAndEnabled && value.isPressed)
            {
                _movement.RequestJump();
            }
        }

        private void OnDisable()
        {
            _movement.SetHorizontalInput(0f);
            _movement.CancelJump();
        }
    }
}
