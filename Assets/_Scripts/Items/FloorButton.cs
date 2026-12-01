using System;
using System.Collections.Generic;
using _Scripts.player;
using UnityEngine;

namespace _Scripts.Items
{
    [RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
    public class FloorButton : MonoBehaviour
    {
        [SerializeField] private bool initiallyActive = true;
        [SerializeField] private Sprite activeOnSprite;
        [SerializeField] private Sprite activeOffSprite;
        [SerializeField] private Sprite inactiveSprite;

        private readonly HashSet<Collider2D> _playerContacts = new HashSet<Collider2D>();
        private SpriteRenderer _spriteRenderer;

        public bool IsActive => initiallyActive;
        public bool IsOn { get; private set; }
        public event Action<bool> OnStateChanged;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            UpdateSprite();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isActiveAndEnabled || !initiallyActive || other.isTrigger ||
                other.GetComponentInParent<PlayerMovement>() == null)
            {
                return;
            }

            if (_playerContacts.Add(other) && !IsOn)
            {
                SetOn(true);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (_playerContacts.Remove(other) && _playerContacts.Count == 0)
            {
                SetOn(false);
            }
        }

        private void OnDisable()
        {
            _playerContacts.Clear();
            if (IsOn)
            {
                SetOn(false);
            }
        }

        private void SetOn(bool isOn)
        {
            IsOn = isOn;
            UpdateSprite();
            OnStateChanged?.Invoke(IsOn);
        }

        private void UpdateSprite()
        {
            _spriteRenderer.sprite = !initiallyActive ? inactiveSprite : IsOn ? activeOnSprite : activeOffSprite;
        }
    }
}
