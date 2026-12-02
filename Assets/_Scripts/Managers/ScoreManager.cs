using UnityEngine;

namespace _Scripts.Managers
{
    /// <summary>
    /// Holds the player's score until the full score system is implemented.
    /// </summary>
    public class ScoreManager : MonoBehaviour
    {
        public int Score { get; private set; }

        public void AddScore(int amount)
        {
            Score += amount;
        }
    }
}