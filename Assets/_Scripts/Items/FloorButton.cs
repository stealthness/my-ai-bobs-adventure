using System;
using System.Collections.Generic;
using _Scripts.player;
using UnityEngine;
using UnityEngine.Events;

namespace _Scripts.Items
{
    /// <summary>
    /// This class represents a floor button in the game. It can be pressed by the player character to trigger actions.
    /// The button can be initially active or inactive, and it changes its sprite based on its state (pressed or unpressed).
    /// It also raises an event when its state changes.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
    public class FloorButton : MonoBehaviour
    {
        [SerializeField] private bool initiallyActive = true;
        [SerializeField] private Sprite activePressedSprite;
        [SerializeField] private Sprite activeUnpressedSprite;
        [SerializeField] private Sprite inactiveSprite;
        [SerializeField] private UnityEvent<bool> onPressedChanged = new UnityEvent<bool>();

        private readonly HashSet<Collider2D> _playerContacts = new HashSet<Collider2D>();
        private SpriteRenderer _spriteRenderer;

        public bool IsActive { get; private set; }
        public bool IsPressed { get; private set; }
        public event Action<bool> OnStateChanged;

        private void Awake()
        {
            IsActive = initiallyActive;
            _spriteRenderer = GetComponent<SpriteRenderer>();
            UpdateSprite();
        }

        public void Toggle()
        {
            ActivateFloorButton(!IsActive);
        }
        
        public void ActivateFloorButton(bool isActive)
        {
            if (IsActive == isActive) return;

            IsActive = isActive;
            if (IsActive && _playerContacts.Count > 0)
            {
                // Player is already standing on the button when it is activated.
                SetPressed(true);
            }
            else if (!IsActive && IsPressed)
            {
                SetPressed(false);
            }
            else
            {
                UpdateSprite();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isActiveAndEnabled || other.isTrigger ||
                other.GetComponentInParent<PlayerMovement>() == null)
            {
                return;
            }

            if (_playerContacts.Add(other) && IsActive && !IsPressed)
            {
                SetPressed(true);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (_playerContacts.Remove(other) && _playerContacts.Count == 0 && IsPressed)
            {
                SetPressed(false);
            }
        
        }

        private void OnDisable()
        {
            _playerContacts.Clear();
            if (IsPressed)
            {
                SetPressed(false);
            }
        }

        private void SetPressed(bool isPressed)
        {
            IsPressed = isPressed;
            UpdateSprite();
            OnStateChanged?.Invoke(IsPressed);
            onPressedChanged.Invoke(IsPressed);
        }
        
        private void UpdateSprite()
        {
            _spriteRenderer.sprite = !IsActive ? inactiveSprite : IsPressed ? activePressedSprite : activeUnpressedSprite;
        }
    }
}
