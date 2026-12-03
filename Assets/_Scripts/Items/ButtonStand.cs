using System;
using System.Collections;
using System.Collections.Generic;
using _Scripts.player;
using UnityEngine;
using UnityEngine.Events;

namespace _Scripts.Items
{
    /// <summary>
    /// ButtonStand script will be attached to a ButtonStand prefab. When a player is in range they will have the option
    /// press the button by performing an action. The button will then trigger and OnPerformAction event.
    /// The button will be toggled between pressed and unpressed state, changing its sprite accordingly.
    /// </summary>
    [RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
    public class ButtonStand : MonoBehaviour, IActionable
    {
        [SerializeField] private bool initiallyOn = true;
        [SerializeField] private Sprite pressedOnSprite;
        [SerializeField] private Sprite unpressedOnSprite;
        [SerializeField] private Sprite pressedOffSprite;
        [SerializeField] private Sprite unpressedOffSprite;
        [SerializeField] private float pressedSpriteDuration = 0.2f;

        [SerializeField] private string actionMessage = "button stand is available to press";
        [SerializeField] private UnityEvent<bool> onPerformAction = new UnityEvent<bool>();

        private readonly Dictionary<Collider2D, PlayerController> _playerContacts =
            new Dictionary<Collider2D, PlayerController>();
        private readonly List<Collider2D> _overlaps = new List<Collider2D>();
        private Collider2D _collider;
        private SpriteRenderer _spriteRenderer;
        private Coroutine _pressRoutine;

        public bool IsPressed { get; private set; }
        public bool IsOn { get; private set; }

        /// <summary>Raised after each press with the new on/off state.</summary>
        public event Action<bool> OnPerformAction;

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            IsOn = initiallyOn;
            UpdateSprite();
        }

        private void OnEnable()
        {
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(Physics2D.GetLayerCollisionMask(gameObject.layer));
            _collider.Overlap(filter, _overlaps);
            foreach (Collider2D other in _overlaps)
            {
                if (!Physics2D.GetIgnoreCollision(_collider, other))
                {
                    RegisterPlayer(other);
                }
            }
            _overlaps.Clear();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isActiveAndEnabled || other.isTrigger)
            {
                return;
            }

            RegisterPlayer(other);
        }

        private void RegisterPlayer(Collider2D other)
        {
            var player = other.GetComponentInParent<PlayerController>();
            if (player != null && !_playerContacts.ContainsKey(other))
            {
                _playerContacts.Add(other, player);
                player.SetActionable(this);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!_playerContacts.TryGetValue(other, out PlayerController player))
            {
                return;
            }

            _playerContacts.Remove(other);
            foreach (PlayerController remainingPlayer in _playerContacts.Values)
            {
                if (remainingPlayer == player)
                {
                    return;
                }
            }

            if (player != null)
            {
                player.ClearActionable(this);
            }
        }

        private void OnDisable()
        {
            foreach (PlayerController player in _playerContacts.Values)
            {
                if (player != null)
                {
                    player.ClearActionable(this);
                }
            }
            _playerContacts.Clear();

            if (_pressRoutine != null)
            {
                StopCoroutine(_pressRoutine);
                _pressRoutine = null;
            }

            IsPressed = false;
            UpdateSprite();
        }

        public string GetActionMessage()
        {
            return actionMessage;
        }

        public void PerformAction()
        {
            if (!isActiveAndEnabled || IsPressed)
            {
                return;
            }

            Debug.Log("ButtonStand PerformAction called");
            Toggle();
            OnPerformAction?.Invoke(IsOn);
            onPerformAction.Invoke(IsOn);
        }

        public void Toggle()
        {
            if (!isActiveAndEnabled || IsPressed)
            {
                return;
            }

            IsOn = !IsOn;
            _pressRoutine = StartCoroutine(ShowPressed());
        }

        private IEnumerator ShowPressed()
        {
            IsPressed = true;
            UpdateSprite();
            yield return new WaitForSeconds(pressedSpriteDuration);
            IsPressed = false;
            UpdateSprite();
            _pressRoutine = null;
        }

        private void UpdateSprite()
        {
            _spriteRenderer.sprite = IsOn
                ? IsPressed ? pressedOnSprite : unpressedOnSprite
                : IsPressed ? pressedOffSprite : unpressedOffSprite;
        }
    }
}