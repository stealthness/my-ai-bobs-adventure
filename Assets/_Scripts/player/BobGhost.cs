using System;
using System.Collections;
using UnityEngine;

namespace _Scripts.player
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class BobGhost : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float speed = 4f;

        private SpriteRenderer _spriteRenderer;

        public bool IsConfigured => speed > 0f && GetComponent<SpriteRenderer>().sprite != null;

        public void Play(Camera gameCamera, SpriteRenderer playerRenderer, Action onComplete)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _spriteRenderer.sharedMaterial = playerRenderer.sharedMaterial;
            _spriteRenderer.sortingLayerID = playerRenderer.sortingLayerID;
            _spriteRenderer.sortingOrder = playerRenderer.sortingOrder;
            StartCoroutine(FloatUp(gameCamera, onComplete));
        }

        private IEnumerator FloatUp(Camera gameCamera, Action onComplete)
        {
            while (gameCamera != null && gameCamera.WorldToViewportPoint(transform.position).y < 1f)
            {
                transform.position += Vector3.up * (speed * Time.deltaTime);
                yield return null;
            }

            if (gameCamera == null)
            {
                Debug.LogError("Main Camera was destroyed during the player death sequence.", this);
            }

            Destroy(gameObject);
            onComplete?.Invoke();
        }
    }
}
