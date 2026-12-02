using System;
using TMPro;
using UnityEngine;

namespace _Scripts.Managers
{
    /// <summary>
    /// Thsis class will manage the Game UI, it will display the score, number lives and the room name.
    /// </summary>
    public class GameUIManager : MonoBehaviour
    {

        public static GameUIManager Instance;
        
        public TextMeshProUGUI scoreText;
        public GameObject[] livesSprites;
        public TextMeshProUGUI roomNameText;
        
        private int _score;
        
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            _score = 0;
        }


        public void UpdateScoreText(int score)
        {
            _score += score;
            scoreText.text = _score.ToString();
            
        }
    }
}