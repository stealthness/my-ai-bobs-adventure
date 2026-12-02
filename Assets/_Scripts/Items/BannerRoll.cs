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
        [SerializeField] private Sprite[] bannerSprites;

        private SpriteRenderer _spriteRenderer;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            SetOpen(initiallyOpen);
            if (bannerSprites.Length > 0)
            {
                openSprite = bannerSprites[0];
            }
        }
        
        public void SetOpen(bool isOpen, int bannerIndex)
        {
            IsOpen = isOpen;
            if (bannerIndex >= 0 && bannerIndex < bannerSprites.Length)
            {
                _spriteRenderer.sprite = IsOpen ? bannerSprites[bannerIndex] : closedSprite;
            }
            else
            {
                _spriteRenderer.sprite = IsOpen ? openSprite : closedSprite;
            }
        }
        

        public void SetOpen(bool isOpen)
        {
            SetOpen(isOpen,0);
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