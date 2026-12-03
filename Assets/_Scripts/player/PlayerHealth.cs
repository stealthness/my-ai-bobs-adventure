using _Scripts.Managers;
using UnityEngine;

namespace _Scripts.player
{
    /// <summary>
    /// Tracks lives and returns the player to their starting position after losing a life.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(PlayerMovement), typeof(PlayerController))]
    public class PlayerHealth : MonoBehaviour
    {
        private const int StartingLives = 3;

        private Rigidbody2D _body;
        private PlayerMovement _movement;
        private PlayerController _controller;
        private Vector2 _respawnPosition;
        private float _lastLifeLostTime = float.NegativeInfinity;

        public int Lives { get; private set; }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _movement = GetComponent<PlayerMovement>();
            _controller = GetComponent<PlayerController>();
            _respawnPosition = _body.position;
            Lives = StartingLives;
        }

        private void Start()
        {
            UpdateLivesUI();
        }

        public void LoseLife()
        {
            if (!isActiveAndEnabled || Lives <= 0 || _lastLifeLostTime == Time.fixedTime)
            {
                return;
            }

            _lastLifeLostTime = Time.fixedTime;
            Lives--;
            UpdateLivesUI();
            _movement.ResetAfterRespawn();
            _body.linearVelocity = Vector2.zero;
            _body.angularVelocity = 0f;

            if (Lives == 0)
            {
                _controller.enabled = false;
                _movement.enabled = false;
                _body.simulated = false;
                Debug.Log("Game over.", this);
                return;
            }

            _body.position = _respawnPosition;
        }

        private void UpdateLivesUI()
        {
            if (GameUIManager.Instance == null)
            {
                Debug.LogError("No GameUIManager found in the scene. Lives cannot be displayed.", this);
                return;
            }

            GameUIManager.Instance.UpdateLives(Lives);
        }
    }
}