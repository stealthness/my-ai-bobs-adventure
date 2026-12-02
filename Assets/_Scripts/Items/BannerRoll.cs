using UnityEngine;

namespace _Scripts.Items
{
    /// <summary>
    /// This class represents a banner roll in the game. It can be used to display banners or flags within the game environment.
    /// The banner Roll can start either in Open or closed state, it can be change by a trigger action.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class BannerRoll : MonoBehaviour
    {
        [SerializeField] private bool initiallyOpen = true;
        [SerializeField] private Sprite openSprite;
        [SerializeField] private Sprite closedSprite;

        private SpriteRenderer _spriteRenderer;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            SetOpen(initiallyOpen);
        }

        public void SetOpen(bool isOpen)
        {
            IsOpen = isOpen;
            _spriteRenderer.sprite = IsOpen ? openSprite : closedSprite;
        }

        public void Open()
        {
            SetOpen(true);
        }

        public void Close()
        {
            SetOpen(false);
        }

        public void Toggle()
        {
            SetOpen(!IsOpen);
        }
    }
}