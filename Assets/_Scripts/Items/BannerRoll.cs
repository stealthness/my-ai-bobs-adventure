using UnityEngine;

namespace _Scripts.Items
{
    /// <summary>
    /// This class represents a banner roll in the game. It can be used to display banners or flags within the game environment.
    /// The banner Roll can start either in Open or closed state, it can be change by a trigger action.
    /// </summary>
    public class BannerRoll : MonoBehaviour
    {
        
        [SerializeField] private bool initiallyOpen = true;
        [SerializeField] private Sprite openSprite;
        [SerializeField] private Sprite closedSprite;

    }
}