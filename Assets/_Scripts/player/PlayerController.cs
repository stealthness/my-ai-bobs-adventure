using _Scripts.Items;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Scripts.player
{
    /// <summary>
    /// This class handles player input and translates it into movement and jump actions for the player character.
    /// It requires a PlayerInput component for input handling and a PlayerMovement component for movement logic.
    /// </summary>
    [RequireComponent(typeof(PlayerInput), typeof(PlayerMovement))]
    public class PlayerController : MonoBehaviour
    {
        private PlayerMovement _movement;
        private IActionable _currentActionable;

        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
        }

        /// <summary>Called by an actionable object when the player enters its range.</summary>
        public void SetActionable(IActionable actionable)
        {
            _currentActionable = actionable;
            Debug.Log($"Press E: {actionable.GetActionMessage()}");
        }

        /// <summary>Called by an actionable object when the player leaves its range.</summary>
        public void ClearActionable(IActionable actionable)
        {
            if (_currentActionable == actionable)
            {
                _currentActionable = null;
            }
        }

        // Bound to the "Interact" action (key 'E').
        private void OnInteract(InputValue value)
        {
            if (isActiveAndEnabled && value.isPressed)
            {
                Debug.Log("E Interact presses");
                _currentActionable?.PerformAction();
            }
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
            _currentActionable = null;
            _movement.SetHorizontalInput(0f);
            _movement.CancelJump();
        }
    }
}
