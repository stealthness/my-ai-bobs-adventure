using System.Collections;
using _Scripts.Managers;
using _Scripts.player;
using UnityEngine;

namespace _Scripts.Items
{
    /// <summary>
    /// This class represents a coin in the game. It can be collected by the player, will trigger a sound effect,
    /// and can be used to increase the player's score and the coin will disappear.
    /// </summary>
    [RequireComponent(typeof(AudioSource), typeof(Animator), typeof(CircleCollider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class Coin : MonoBehaviour
    {
        private const int DefaultScoreValue = 100;
        [SerializeField, Min(1)] private int scoreValue = DefaultScoreValue;

        private AudioSource _audioSource;
        private bool _collected;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            if (!_audioSource.clip)
            {
                Debug.LogWarning("No pickup sound assigned to the coin's AudioSource.", this);
            }
            if (!GetComponent<CircleCollider2D>().isTrigger)
            {
                Debug.LogError("Coin collider must be configured as a trigger.", this);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isActiveAndEnabled || _collected || other.isTrigger ||
                other.GetComponentInParent<PlayerMovement>() == null)
            {
                return;
            }

            

            _collected = true;
            if (!ScoreManager.Instance)
            {
                Debug.LogError("No ScoreManager found in the scene. Coin collection will not increase score.", this);
            }
            else
            {
                ScoreManager.Instance.AddScore(scoreValue);
            }
            GetComponent<Collider2D>().enabled = false;
            GetComponent<Animator>().enabled = false;
            GetComponent<SpriteRenderer>().enabled = false;

            if (_audioSource.clip)
            {
                _audioSource.Play();
                StartCoroutine(DestroyAfterSound());
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private IEnumerator DestroyAfterSound()
        {
            while (_audioSource.isPlaying)
            {
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}